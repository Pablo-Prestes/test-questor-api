using CaseTestQuestor.Application.DTOs.Requests;
using CaseTestQuestor.Application.DTOs.Responses;
using CaseTestQuestor.Application.Exceptions;
using CaseTestQuestor.Domain.Entities;
using CaseTestQuestor.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;
using MapsterMapper;

namespace CaseTestQuestor.Application.Services.Boletos;

public class BoletoService : IBoletoService
{
    private readonly IBoletoRepository _boletoRepository;
    private readonly IBancoRepository _bancoRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IValidator<RequestRegisterBoletoJson> _boletoValidator;

    public BoletoService(
        IBoletoRepository boletoRepository,
        IBancoRepository bancoRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IValidator<RequestRegisterBoletoJson> boletoValidator)
    {
        _boletoRepository = boletoRepository;
        _bancoRepository = bancoRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _boletoValidator = boletoValidator;
    }

    public async Task<ResponseBoletoJson> Register(RequestRegisterBoletoJson request)
    {
        await Validate(request);

        Boleto boleto = _mapper.Map<Boleto>(request);

        await _boletoRepository.Add(boleto);
        await _unitOfWork.Commit();

        // Relê com o Banco incluído (a navigation não vem preenchida no insert).
        Boleto? saved = await _boletoRepository.GetById(boleto.Id);
        return ToResponse(saved!, DateOnly.FromDateTime(DateTime.Today));
    }

    public async Task<ResponseBoletoJson> GetById(long id)
    {
        Boleto? boleto = await _boletoRepository.GetById(id);
        if (boleto is null)
            throw new NotFoundException($"Boleto com id '{id}' não encontrado.");

        // Regra de negócio: se vencido, o valor sai com o juros total do banco.
        return ToResponse(boleto, DateOnly.FromDateTime(DateTime.Today));
    }

    private async Task Validate(RequestRegisterBoletoJson request)
    {
        ValidationResult result = _boletoValidator.Validate(request);

        List<string> errors = result.Errors
            .Select(e => $"{e.PropertyName}: {e.ErrorMessage}")
            .ToList();

        // Só checa a existência do banco se o BancoId em si já passou na validação básica.
        if (request.BancoId > 0)
        {
            Banco? bank = await _bancoRepository.GetById(request.BancoId);
            if (bank is null)
                errors.Add($"BancoId: Banco com id '{request.BancoId}' não existe.");
        }

        if (errors.Any())
            throw new ErrorOnValidationException(errors);
    }

    private ResponseBoletoJson ToResponse(Boleto boleto, DateOnly referenceDate)
    {
        ResponseBoletoJson response = _mapper.Map<ResponseBoletoJson>(boleto);
        response.Vencido = boleto.EstaVencido(referenceDate);
        response.ValorAtualizado = boleto.CalcularValorAtualizado(referenceDate);
        return response;
    }
}
