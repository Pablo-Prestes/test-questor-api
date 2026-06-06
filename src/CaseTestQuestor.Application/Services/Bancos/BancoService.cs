using CaseTestQuestor.Application.DTOs.Requests;
using CaseTestQuestor.Application.DTOs.Responses;
using CaseTestQuestor.Application.Exceptions;
using CaseTestQuestor.Domain.Entities;
using CaseTestQuestor.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;
using MapsterMapper;

namespace CaseTestQuestor.Application.Services.Bancos;

public class BancoService : IBancoService
{
    private readonly IBancoRepository _bancoRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IValidator<RequestRegisterBancoJson> _bancoValidator;

    public BancoService(
        IBancoRepository bancoRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IValidator<RequestRegisterBancoJson> bancoValidator)
    {
        _bancoRepository = bancoRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _bancoValidator = bancoValidator;
    }

    public async Task<ResponseBancoJson> Register(RequestRegisterBancoJson request)
    {
        Validate(request);

        Banco? existingBank = await _bancoRepository.GetByCodigo(request.Codigo);
        if (existingBank is not null)
            throw new ConflictException($"Já existe um banco com o código '{request.Codigo}'.");

        Banco bank = _mapper.Map<Banco>(request);

        await _bancoRepository.Add(bank);
        await _unitOfWork.Commit();

        return _mapper.Map<ResponseBancoJson>(bank);
    }

    public async Task<IReadOnlyCollection<ResponseBancoJson>> GetAll()
    {
        IReadOnlyCollection<Banco> banks = await _bancoRepository.GetAll();
        return _mapper.Map<IReadOnlyCollection<ResponseBancoJson>>(banks);
    }

    public async Task<ResponseBancoJson> GetByCodigo(string codigo)
    {
        Banco? bank = await _bancoRepository.GetByCodigo(codigo);
        if (bank is null)
            throw new NotFoundException($"Banco com código '{codigo}' não encontrado.");

        return _mapper.Map<ResponseBancoJson>(bank);
    }

    private void Validate(RequestRegisterBancoJson request)
    {
        ValidationResult result = _bancoValidator.Validate(request);
        if (result.IsValid)
            return;

        List<string> errors = result.Errors
            .Select(e => $"{e.PropertyName}: {e.ErrorMessage}")
            .ToList();

        throw new ErrorOnValidationException(errors);
    }
}
