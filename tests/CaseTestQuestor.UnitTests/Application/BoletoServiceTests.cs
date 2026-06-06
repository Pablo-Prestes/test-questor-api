using CaseTestQuestor.Application.DTOs.Requests;
using CaseTestQuestor.Application.DTOs.Responses;
using CaseTestQuestor.Application.Exceptions;
using CaseTestQuestor.Application.Services.Boletos;
using CaseTestQuestor.Domain.Entities;
using CaseTestQuestor.Domain.Repositories;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using MapsterMapper;
using Moq;
using Xunit;

namespace CaseTestQuestor.UnitTests.Application;

public class BoletoServiceTests
{
    private readonly Mock<IBoletoRepository> _boletoRepository = new();
    private readonly Mock<IBancoRepository> _bancoRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IMapper> _mapper = new();
    private readonly Mock<IValidator<RequestRegisterBoletoJson>> _boletoValidator = new();
    private readonly BoletoService _service;

    public BoletoServiceTests()
    {
        _service = new BoletoService(
            _boletoRepository.Object,
            _bancoRepository.Object,
            _unitOfWork.Object,
            _mapper.Object,
            _boletoValidator.Object);
    }

    private void SetupValidationSuccess() =>
        _boletoValidator
            .Setup(v => v.Validate(It.IsAny<RequestRegisterBoletoJson>()))
            .Returns(new ValidationResult());

    private void SetupValidationFailure(params string[] messages)
    {
        List<ValidationFailure> failures = messages
            .Select(m => new ValidationFailure("Field", m))
            .ToList();

        _boletoValidator
            .Setup(v => v.Validate(It.IsAny<RequestRegisterBoletoJson>()))
            .Returns(new ValidationResult(failures));
    }

    [Fact]
    public async Task Register_should_persist_and_return_response_when_valid()
    {
        SetupValidationSuccess();
        RequestRegisterBoletoJson request = new() { BancoId = 1, Valor = 300m, DataVencimento = new DateOnly(2099, 1, 1) };

        _bancoRepository.Setup(r => r.GetById(1)).ReturnsAsync(new Banco { Id = 1, PercentualJuros = 2m });

        Boleto boleto = new() { Valor = 300m, DataVencimento = new DateOnly(2099, 1, 1), BancoId = 1 };
        _mapper.Setup(m => m.Map<Boleto>(It.IsAny<RequestRegisterBoletoJson>())).Returns(boleto);
        _boletoRepository.Setup(r => r.Add(boleto)).Returns(Task.CompletedTask);
        _unitOfWork.Setup(u => u.Commit()).Returns(Task.CompletedTask);

        Boleto saved = new()
        {
            Id = 5,
            Valor = 300m,
            DataVencimento = new DateOnly(2099, 1, 1),
            BancoId = 1,
            Banco = new Banco { Id = 1, PercentualJuros = 2m }
        };
        _boletoRepository.Setup(r => r.GetById(It.IsAny<long>())).ReturnsAsync(saved);
        _mapper.Setup(m => m.Map<ResponseBoletoJson>(It.IsAny<Boleto>()))
            .Returns(new ResponseBoletoJson { Id = 5, Valor = 300m, DataVencimento = new DateOnly(2099, 1, 1), BancoId = 1 });

        ResponseBoletoJson result = await _service.Register(request);

        result.Id.Should().Be(5);
        result.Vencido.Should().BeFalse();
        result.ValorAtualizado.Should().Be(300m);
        _boletoRepository.Verify(r => r.Add(boleto), Times.Once);
        _unitOfWork.Verify(u => u.Commit(), Times.Once);
    }

    [Fact]
    public async Task Register_should_throw_validation_when_request_invalid()
    {
        SetupValidationFailure("Valor deve ser maior que zero.");
        RequestRegisterBoletoJson request = new() { BancoId = 0 }; // BancoId 0 skips the bank-exists check

        Func<Task> act = async () => await _service.Register(request);

        (await act.Should().ThrowAsync<ErrorOnValidationException>())
            .Which.GetErrors().Should().ContainMatch("*Valor deve ser maior que zero*");
        _boletoRepository.Verify(r => r.Add(It.IsAny<Boleto>()), Times.Never);
        _unitOfWork.Verify(u => u.Commit(), Times.Never);
    }

    [Fact]
    public async Task Register_should_throw_validation_when_bank_does_not_exist()
    {
        SetupValidationSuccess();
        RequestRegisterBoletoJson request = new() { BancoId = 999, Valor = 100m };
        _bancoRepository.Setup(r => r.GetById(999)).ReturnsAsync((Banco?)null);

        Func<Task> act = async () => await _service.Register(request);

        (await act.Should().ThrowAsync<ErrorOnValidationException>())
            .Which.GetErrors().Should().ContainMatch("*Banco com id '999' não existe*");
        _boletoRepository.Verify(r => r.Add(It.IsAny<Boleto>()), Times.Never);
    }

    [Fact]
    public async Task GetById_should_return_boleto_with_interest_when_overdue()
    {
        Boleto boleto = new()
        {
            Id = 1,
            Valor = 1000m,
            DataVencimento = new DateOnly(2020, 1, 1),
            BancoId = 1,
            Banco = new Banco { Id = 1, PercentualJuros = 2m }
        };
        _boletoRepository.Setup(r => r.GetById(1)).ReturnsAsync(boleto);
        _mapper.Setup(m => m.Map<ResponseBoletoJson>(It.IsAny<Boleto>()))
            .Returns(new ResponseBoletoJson { Id = 1, Valor = 1000m, DataVencimento = new DateOnly(2020, 1, 1) });

        ResponseBoletoJson result = await _service.GetById(1);

        result.Vencido.Should().BeTrue();
        result.ValorAtualizado.Should().Be(1020.00m);
    }

    [Fact]
    public async Task GetById_should_return_original_value_when_not_overdue()
    {
        Boleto boleto = new()
        {
            Id = 2,
            Valor = 500m,
            DataVencimento = new DateOnly(2099, 12, 31),
            BancoId = 1,
            Banco = new Banco { Id = 1, PercentualJuros = 2m }
        };
        _boletoRepository.Setup(r => r.GetById(2)).ReturnsAsync(boleto);
        _mapper.Setup(m => m.Map<ResponseBoletoJson>(It.IsAny<Boleto>()))
            .Returns(new ResponseBoletoJson { Id = 2, Valor = 500m });

        ResponseBoletoJson result = await _service.GetById(2);

        result.Vencido.Should().BeFalse();
        result.ValorAtualizado.Should().Be(500m);
    }

    [Fact]
    public async Task GetById_should_throw_notfound_when_missing()
    {
        _boletoRepository.Setup(r => r.GetById(999)).ReturnsAsync((Boleto?)null);

        Func<Task> act = async () => await _service.GetById(999);

        (await act.Should().ThrowAsync<NotFoundException>())
            .Which.ErrorCode.Should().Be("RESOURCE_NOT_FOUND");
    }
}
