using CaseTestQuestor.Application.DTOs.Responses;

namespace CaseTestQuestor.Application.Services.Tokens;

public interface ITokenService
{
    /// <summary>Gera um novo token (invalidando o anterior) e o retorna com a expiração.</summary>
    Task<ResponseTokenJson> Generate();

    /// <summary>Valida o token; lança InvalidTokenException se ausente, inválido ou expirado.</summary>
    Task Validate(string? token);
}
