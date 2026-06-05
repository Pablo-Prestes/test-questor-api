using CaseTestQuestor.API.Swagger;
using CaseTestQuestor.Application.DTOs.Requests;
using CaseTestQuestor.Application.DTOs.Responses;
using CaseTestQuestor.Application.Services.Boletos;
using Microsoft.AspNetCore.Mvc;

namespace CaseTestQuestor.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BoletosController : ControllerBase
{
    [HttpPost]
    [EndpointDoc("RegisterBoleto", "Cadastra um novo boleto")]
    [ProducesResponseType(typeof(ResponseBoletoJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(
        [FromServices] IBoletoService service,
        [FromBody] RequestRegisterBoletoJson request)
    {
        var response = await service.Register(request);
        return Created(string.Empty, response);
    }

    [HttpGet("{id:long}")]
    [EndpointDoc("GetBoletoById", "Busca um boleto pelo id (calcula juros se vencido)")]
    [ProducesResponseType(typeof(ResponseBoletoJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        [FromServices] IBoletoService service,
        long id)
    {
        var response = await service.GetById(id);
        return Ok(response);
    }
}
