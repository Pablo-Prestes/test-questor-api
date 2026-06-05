using CaseTestQuestor.Application.DTOs.Requests;
using CaseTestQuestor.Application.DTOs.Responses;
using CaseTestQuestor.Application.Exceptions;
using CaseTestQuestor.Domain.Entities;
using CaseTestQuestor.Domain.Repositories;
using FluentValidation;
using MapsterMapper;

namespace CaseTestQuestor.Application.Services.Boletos;

public class BoletoService : IBoletoService
{
    private readonly IBoletoRepository _repository;
    private readonly IBancoRepository _bancoRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IValidator<RequestRegisterBoletoJson> _validator;

    public BoletoService(
        IBoletoRepository repository,
        IBancoRepository bancoRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IValidator<RequestRegisterBoletoJson> validator)
    {
        _repository = repository;
        _bancoRepository = bancoRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<ResponseBoletoJson> Register(RequestRegisterBoletoJson request)
    {
        await Validate(request);

        var boleto = _mapper.Map<Boleto>(request);

        await _repository.Add(boleto);
        await _unitOfWork.Commit();

        // Relê com o Banco incluído (a navigation não vem preenchida no insert).
        var salvo = await _repository.GetById(boleto.Id);
        return ToResponse(salvo!, DateOnly.FromDateTime(DateTime.Today));
    }

    public async Task<ResponseBoletoJson> GetById(long id)
    {
        var boleto = await _repository.GetById(id);
        if (boleto is null)
            throw new NotFoundException($"Boleto com id '{id}' não encontrado.");

        // Regra de negócio: se vencido, o valor sai com o juros total do banco.
        return ToResponse(boleto, DateOnly.FromDateTime(DateTime.Today));
    }

    private async Task Validate(RequestRegisterBoletoJson request)
    {
        var result = _validator.Validate(request);

        var errors = result.Errors
            .Select(e => $"{e.PropertyName}: {e.ErrorMessage}")
            .ToList();

        // Só checa a existência do banco se o BancoId em si já passou na validação básica.
        if (request.BancoId > 0)
        {
            var banco = await _bancoRepository.GetById(request.BancoId);
            if (banco is null)
                errors.Add($"BancoId: Banco com id '{request.BancoId}' não existe.");
        }

        if (errors.Any())
            throw new ErrorOnValidationException(errors);
    }

    private ResponseBoletoJson ToResponse(Boleto boleto, DateOnly dataReferencia)
    {
        var response = _mapper.Map<ResponseBoletoJson>(boleto);
        response.Vencido = boleto.EstaVencido(dataReferencia);
        response.ValorAtualizado = boleto.CalcularValorAtualizado(dataReferencia);
        return response;
    }
}
