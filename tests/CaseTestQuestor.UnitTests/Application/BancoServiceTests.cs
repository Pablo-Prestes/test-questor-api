using CaseTestQuestor.Application.DTOs.Requests;
using CaseTestQuestor.Application.DTOs.Responses;
using CaseTestQuestor.Application.Exceptions;
using CaseTestQuestor.Application.Services.Bancos;
using CaseTestQuestor.Domain.Entities;
using CaseTestQuestor.Domain.Repositories;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using MapsterMapper;
using Moq;
using Xunit;

namespace CaseTestQuestor.UnitTests.Application;

public class BancoServiceTests
{
    private readonly Mock<IBancoRepository> _bancoRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IMapper> _mapper = new();
    private readonly Mock<IValidator<RequestRegisterBancoJson>> _bancoValidator = new();
    private readonly BancoService _service;

    public BancoServiceTests()
    {
        _service = new BancoService(_bancoRepository.Object, _unitOfWork.Object, _mapper.Object, _bancoValidator.Object);
    }

    private void SetupValidationSuccess() =>
        _bancoValidator
            .Setup(v => v.Validate(It.IsAny<RequestRegisterBancoJson>()))
            .Returns(new ValidationResult());

    private void SetupValidationFailure(params string[] messages)
    {
        List<ValidationFailure> failures = messages
            .Select(m => new ValidationFailure("Field", m))
            .ToList();

        _bancoValidator
            .Setup(v => v.Validate(It.IsAny<RequestRegisterBancoJson>()))
            .Returns(new ValidationResult(failures));
    }

    [Fact]
    public async Task Register_should_persist_and_return_response_when_valid()
    {
        SetupValidationSuccess();
        RequestRegisterBancoJson request = new() { Nome = "Itau", Codigo = "341", PercentualJuros = 2m };
        Banco bank = new() { Id = 1, Nome = "Itau", Codigo = "341", PercentualJuros = 2m };
        ResponseBancoJson expected = new() { Id = 1, Nome = "Itau", Codigo = "341", PercentualJuros = 2m };

        _bancoRepository.Setup(r => r.GetByCodigo("341")).ReturnsAsync((Banco?)null);
        _mapper.Setup(m => m.Map<Banco>(It.IsAny<RequestRegisterBancoJson>())).Returns(bank);
        _bancoRepository.Setup(r => r.Add(bank)).Returns(Task.CompletedTask);
        _unitOfWork.Setup(u => u.Commit()).Returns(Task.CompletedTask);
        _mapper.Setup(m => m.Map<ResponseBancoJson>(bank)).Returns(expected);

        ResponseBancoJson result = await _service.Register(request);

        result.Should().BeEquivalentTo(expected);
        _bancoRepository.Verify(r => r.Add(bank), Times.Once);
        _unitOfWork.Verify(u => u.Commit(), Times.Once);
    }

    [Fact]
    public async Task Register_should_throw_validation_and_not_persist_when_invalid()
    {
        SetupValidationFailure("Nome do banco é obrigatório.");
        RequestRegisterBancoJson request = new();

        Func<Task> act = async () => await _service.Register(request);

        (await act.Should().ThrowAsync<ErrorOnValidationException>())
            .Which.GetErrors().Should().ContainMatch("*Nome do banco é obrigatório*");
        _bancoRepository.Verify(r => r.Add(It.IsAny<Banco>()), Times.Never);
        _unitOfWork.Verify(u => u.Commit(), Times.Never);
    }

    [Fact]
    public async Task Register_should_throw_conflict_when_code_already_exists()
    {
        SetupValidationSuccess();
        RequestRegisterBancoJson request = new() { Nome = "Itau", Codigo = "341", PercentualJuros = 2m };
        _bancoRepository.Setup(r => r.GetByCodigo("341")).ReturnsAsync(new Banco { Id = 9, Codigo = "341" });

        Func<Task> act = async () => await _service.Register(request);

        ConflictException exception = (await act.Should().ThrowAsync<ConflictException>()).Which;
        exception.StatusCode.Should().Be(409);
        exception.ErrorCode.Should().Be("CONFLICT");
        _bancoRepository.Verify(r => r.Add(It.IsAny<Banco>()), Times.Never);
        _unitOfWork.Verify(u => u.Commit(), Times.Never);
    }

    [Fact]
    public async Task GetByCodigo_should_return_response_when_found()
    {
        Banco bank = new() { Id = 1, Codigo = "341" };
        ResponseBancoJson expected = new() { Id = 1, Codigo = "341" };
        _bancoRepository.Setup(r => r.GetByCodigo("341")).ReturnsAsync(bank);
        _mapper.Setup(m => m.Map<ResponseBancoJson>(bank)).Returns(expected);

        ResponseBancoJson result = await _service.GetByCodigo("341");

        result.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task GetByCodigo_should_throw_notfound_when_missing()
    {
        _bancoRepository.Setup(r => r.GetByCodigo("999")).ReturnsAsync((Banco?)null);

        Func<Task> act = async () => await _service.GetByCodigo("999");

        (await act.Should().ThrowAsync<NotFoundException>())
            .Which.ErrorCode.Should().Be("RESOURCE_NOT_FOUND");
    }

    [Fact]
    public async Task GetAll_should_return_mapped_list()
    {
        List<Banco> banks = new() { new Banco { Id = 1 }, new Banco { Id = 2 } };
        List<ResponseBancoJson> expected = new() { new() { Id = 1 }, new() { Id = 2 } };
        _bancoRepository.Setup(r => r.GetAll()).ReturnsAsync(banks);
        _mapper.Setup(m => m.Map<IReadOnlyCollection<ResponseBancoJson>>(banks)).Returns(expected);

        IReadOnlyCollection<ResponseBancoJson> result = await _service.GetAll();

        result.Should().HaveCount(2);
    }
}
