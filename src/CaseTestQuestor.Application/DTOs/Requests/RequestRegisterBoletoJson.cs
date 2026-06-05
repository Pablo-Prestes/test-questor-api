namespace CaseTestQuestor.Application.DTOs.Requests;

public class RequestRegisterBoletoJson
{
    public string NomePagador { get; set; } = string.Empty;
    public string DocumentoPagador { get; set; } = string.Empty;
    public string NomeBeneficiario { get; set; } = string.Empty;
    public string DocumentoBeneficiario { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public DateOnly DataVencimento { get; set; }
    public string? Observacao { get; set; }
    public long BancoId { get; set; }
}
