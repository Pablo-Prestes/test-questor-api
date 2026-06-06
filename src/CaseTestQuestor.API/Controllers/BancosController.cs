using CaseTestQuestor.API.Filters;
using CaseTestQuestor.API.Swagger;
using CaseTestQuestor.Application.DTOs.Requests;
using CaseTestQuestor.Application.DTOs.Responses;
using CaseTestQuestor.Application.Services.Bancos;
using Microsoft.AspNetCore.Mvc;

namespace CaseTestQuestor.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[ServiceFilter(typeof(TokenAuthorizationFilter))] 
public class BancosController : ControllerBase
{
    [HttpPost]
    [EndpointDoc("RegisterBanco", "Cadastra um novo banco (requer token de acesso)")]
    [ProducesResponseType(typeof(ResponseBancoJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(
        [FromServices] IBancoService service,
        [FromBody] RequestRegisterBancoJson request)
    {
        ResponseBancoJson response = await service.Register(request);
        return Created(string.Empty, response);
    }

    [HttpGet]
    [EndpointDoc("GetAllBancos", "Lista todos os bancos (requer token de acesso)")]
    [ProducesResponseType(typeof(IReadOnlyCollection<ResponseBancoJson>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll([FromServices] IBancoService service)
    {
        IReadOnlyCollection<ResponseBancoJson> response = await service.GetAll();
        return Ok(response);
    }

    [HttpGet("{codigo}")]
    [EndpointDoc("GetBancoByCodigo", "Busca um banco pelo código (requer token de acesso)")]
    [ProducesResponseType(typeof(ResponseBancoJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByCodigo(
        [FromServices] IBancoService service,
        string codigo)
    {
        ResponseBancoJson response = await service.GetByCodigo(codigo);
        return Ok(response);
    }
}
