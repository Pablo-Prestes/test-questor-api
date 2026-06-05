using CaseTestQuestor.Application.DTOs.Requests;
using CaseTestQuestor.Application.DTOs.Responses;

namespace CaseTestQuestor.Application.Services.Boletos;

public interface IBoletoService
{
    Task<ResponseBoletoJson> Register(RequestRegisterBoletoJson request);
    Task<ResponseBoletoJson> GetById(long id);
}
