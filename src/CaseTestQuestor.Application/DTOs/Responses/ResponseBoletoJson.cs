namespace CaseTestQuestor.Application.DTOs.Responses;

public class ResponseBoletoJson
{
    public long Id { get; set; }
    public string NomePagador { get; set; } = string.Empty;
    public string DocumentoPagador { get; set; } = string.Empty;
    public string NomeBeneficiario { get; set; } = string.Empty;
    public string DocumentoBeneficiario { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public DateOnly DataVencimento { get; set; }
    public string? Observacao { get; set; }
    public long BancoId { get; set; }

    /// <summary>True se o boleto estiver vencido na data da consulta.</summary>
    public bool Vencido { get; set; }

    /// <summary>
    /// Valor a pagar: igual ao Valor se em dia; com o juros total do banco se vencido.
    /// </summary>
    public decimal ValorAtualizado { get; set; }
}
