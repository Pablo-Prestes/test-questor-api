using CaseTestQuestor.Application.DTOs.Requests;
using CaseTestQuestor.Application.DTOs.Responses;
using CaseTestQuestor.Application.Exceptions;
using CaseTestQuestor.Domain.Entities;
using CaseTestQuestor.Domain.Repositories;
using FluentValidation;
using MapsterMapper;

namespace CaseTestQuestor.Application.Services.Bancos;

public class BancoService : IBancoService
{
    private readonly IBancoRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IValidator<RequestRegisterBancoJson> _validator;

    public BancoService(
        IBancoRepository repository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IValidator<RequestRegisterBancoJson> validator)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<ResponseBancoJson> Register(RequestRegisterBancoJson request)
    {
        Validate(request);

        var jaExiste = await _repository.GetByCodigo(request.Codigo);
        if (jaExiste is not null)
            throw new ConflictException(
                $"Já existe um banco com o código '{request.Codigo}'.", "DUPLICATE_CODE");

        var banco = _mapper.Map<Banco>(request);

        await _repository.Add(banco);
        await _unitOfWork.Commit();

        return _mapper.Map<ResponseBancoJson>(banco);
    }

    public async Task<IReadOnlyCollection<ResponseBancoJson>> GetAll()
    {
        var bancos = await _repository.GetAll();
        return _mapper.Map<IReadOnlyCollection<ResponseBancoJson>>(bancos);
    }

    public async Task<ResponseBancoJson> GetByCodigo(string codigo)
    {
        var banco = await _repository.GetByCodigo(codigo);
        if (banco is null)
            throw new NotFoundException($"Banco com código '{codigo}' não encontrado.");

        return _mapper.Map<ResponseBancoJson>(banco);
    }

    private void Validate(RequestRegisterBancoJson request)
    {
        var result = _validator.Validate(request);
        if (result.IsValid)
            return;

        var errors = result.Errors
            .Select(e => $"{e.PropertyName}: {e.ErrorMessage}")
            .ToList();

        throw new ErrorOnValidationException(errors);
    }
}
