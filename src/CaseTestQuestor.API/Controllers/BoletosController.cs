using CaseTestQuestor.API.Filters;
using CaseTestQuestor.API.Swagger;
using CaseTestQuestor.Application.DTOs.Requests;
using CaseTestQuestor.Application.DTOs.Responses;
using CaseTestQuestor.Application.Services.Boletos;
using Microsoft.AspNetCore.Mvc;

namespace CaseTestQuestor.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[ServiceFilter(typeof(TokenAuthorizationFilter))] 
public class BoletosController : ControllerBase
{
    [HttpPost]
    [EndpointDoc("RegisterBoleto", "Cadastra um novo boleto (requer token de acesso)")]
    [ProducesResponseType(typeof(ResponseBoletoJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Register(
        [FromServices] IBoletoService service,
        [FromBody] RequestRegisterBoletoJson request)
    {
        ResponseBoletoJson response = await service.Register(request);
        return Created(string.Empty, response);
    }

    [HttpGet("{id:long}")]
    [EndpointDoc("GetBoletoById", "Busca um boleto pelo id (requer token; calcula juros se vencido)")]
    [ProducesResponseType(typeof(ResponseBoletoJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        [FromServices] IBoletoService service,
        long id)
    {
        ResponseBoletoJson response = await service.GetById(id);
        return Ok(response);
    }
}
