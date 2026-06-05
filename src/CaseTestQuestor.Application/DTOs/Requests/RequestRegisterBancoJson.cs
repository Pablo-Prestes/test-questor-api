namespace CaseTestQuestor.Application.DTOs.Requests;

public class RequestRegisterBancoJson
{
    public string Nome { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public decimal PercentualJuros { get; set; }
}
