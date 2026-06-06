namespace CaseTestQuestor.Application.DTOs.Responses;

public class ResponseTokenJson
{
    public string Token { get; set; } = string.Empty;

    /// <summary>Instante (UTC) em que o token expira.</summary>
    public DateTime ExpiraEmUtc { get; set; }
}
