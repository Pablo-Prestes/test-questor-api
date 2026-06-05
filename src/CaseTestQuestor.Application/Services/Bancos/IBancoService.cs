using CaseTestQuestor.Application.DTOs.Requests;
using CaseTestQuestor.Application.DTOs.Responses;

namespace CaseTestQuestor.Application.Services.Bancos;

public interface IBancoService
{
    Task<ResponseBancoJson> Register(RequestRegisterBancoJson request);
    Task<IReadOnlyCollection<ResponseBancoJson>> GetAll();
    Task<ResponseBancoJson> GetByCodigo(string codigo);
}
