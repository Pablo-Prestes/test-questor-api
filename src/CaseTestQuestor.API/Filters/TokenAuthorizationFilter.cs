using CaseTestQuestor.Application.Services.Tokens;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CaseTestQuestor.API.Filters;

/// <summary>
/// Exige um token de acesso válido no header "Authorization: Bearer &lt;token&gt;".
/// Token ausente/inválido/expirado dispara InvalidTokenException.
///
/// É um ACTION filter (não authorization filter) de propósito: assim a exceção
/// personalizada passa pelo ExceptionFilter global e sai no contrato de erro padrão.
/// </summary>
public class TokenAuthorizationFilter : IAsyncActionFilter
{
    private readonly ITokenService _tokenService;

    public TokenAuthorizationFilter(ITokenService tokenService) => _tokenService = tokenService;

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        string headerValue = context.HttpContext.Request.Headers["Authorization"].ToString();
        string? token = ExtractToken(headerValue);

        await _tokenService.Validate(token); // lança InvalidTokenException se inválido

        await next();
    }

    private static string? ExtractToken(string headerValue)
    {
        if (string.IsNullOrWhiteSpace(headerValue))
            return null;

        const string prefix = "Bearer ";
        return headerValue.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
            ? headerValue[prefix.Length..].Trim()
            : headerValue.Trim();
    }
}
