using System.Text.Json.Serialization;

namespace CaseTestQuestor.Application.DTOs.Responses;

/// <summary>
/// Envelope único de erro da API. O cliente trata genérico olhando status + code,
/// mostra message e itera details quando vier preenchido.
/// details é omitido quando vazio (hoje só a validação o preenche).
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
