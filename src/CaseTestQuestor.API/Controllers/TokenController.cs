using CaseTestQuestor.API.Swagger;
using CaseTestQuestor.Application.DTOs.Responses;
using CaseTestQuestor.Application.Services.Tokens;
using Microsoft.AspNetCore.Mvc;

namespace CaseTestQuestor.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TokenController : ControllerBase
{
    [HttpPost]
    [EndpointDoc("GerarToken", "Gera um novo token de acesso (invalida o anterior)")]
    [ProducesResponseType(typeof(ResponseTokenJson), StatusCodes.Status201Created)]
    public async Task<IActionResult> Gerar([FromServices] ITokenService service)
    {
        ResponseTokenJson response = await service.Generate();
        return Created(string.Empty, response);
    }
}
