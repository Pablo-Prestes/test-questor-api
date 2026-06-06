using CaseTestQuestor.Application.DTOs.Responses;
using CaseTestQuestor.Application.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CaseTestQuestor.API.Filters;

/// <summary>
/// Filtro global que traduz qualquer exceção para o contrato único ResponseErrorJson.
/// - Exceções de negócio (CaseTestQuestorException) viram o status/código apropriado.
/// - Qualquer outra exceção vira um 500 genérico, sem vazar detalhes internos.
/// </summary>
public class ExceptionFilter : IExceptionFilter
{
    private readonly ILogger<ExceptionFilter> _logger;

    public ExceptionFilter(ILogger<ExceptionFilter> logger) => _logger = logger;

    public void OnException(ExceptionContext context)
    {
        if (context.Exception is CaseTestQuestorException businessException)
            HandleBusinessException(context, businessException);
        else
            HandleUnknownException(context);
    }

    private static void HandleBusinessException(ExceptionContext context, CaseTestQuestorException exception)
    {
        IList<string> errors = exception.GetErrors();

        ResponseErrorJson response = new ResponseErrorJson
        {
            Status = exception.StatusCode,
            Message = exception.Message,
            Code = exception.ErrorCode,
            Timestamp = Now(),
            Details = errors.Any() ? errors : null // omitido quando vazio
        };

        context.HttpContext.Response.StatusCode = exception.StatusCode;
        context.Result = new ObjectResult(response);
    }

    private void HandleUnknownException(ExceptionContext context)
    {
        // Log completo fica no servidor (para diagnóstico); o cliente recebe só o genérico.
        _logger.LogError(context.Exception, "Erro não tratado na requisição.");

        ResponseErrorJson response = new ResponseErrorJson
        {
            Status = 500,
            Message = "Erro interno no servidor.",
            Code = "INTERNAL_SERVER_ERROR",
            Timestamp = Now()
        };

        context.HttpContext.Response.StatusCode = 500;
        context.Result = new ObjectResult(response);
    }

    private static string Now() => DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
}
