using System.Text.Json.Serialization;

namespace CaseTestQuestor.Application.DTOs.Responses;

/// <summary>
/// Contrato único de erro da API.
/// - 400: details traz a lista de erros de validação (1..N).
/// - 409/404: só "message"; "details" é omitido.
/// - 500: details traz UMA mensagem genérica (sem vazar detalhes internos).
/// </summary>
public class ResponseErrorJson
{
    public int Status { get; set; }
    public string Message { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IList<string>? Details { get; set; }
}
