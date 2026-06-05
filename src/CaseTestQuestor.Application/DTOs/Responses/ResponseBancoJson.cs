namespace CaseTestQuestor.Application.DTOs.Responses;

public class ResponseBancoJson
{
    public long Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public decimal PercentualJuros { get; set; }
}
