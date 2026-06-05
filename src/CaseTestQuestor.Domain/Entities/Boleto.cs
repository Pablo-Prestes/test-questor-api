namespace CaseTestQuestor.Domain.Entities;

public class Boleto : EntityBase
{
    public string NomePagador { get; set; } = string.Empty;
    public string DocumentoPagador { get; set; } = string.Empty;       // CPF/CNPJ (somente dígitos)
    public string NomeBeneficiario { get; set; } = string.Empty;
    public string DocumentoBeneficiario { get; set; } = string.Empty;  // CPF/CNPJ (somente dígitos)
    public decimal Valor { get; set; }
    public DateOnly DataVencimento { get; set; }
    public string? Observacao { get; set; }

    public long BancoId { get; set; }
    public Banco? Banco { get; set; }

    public bool EstaVencido(DateOnly dataReferencia) => dataReferencia > DataVencimento;

    /// <summary>
    /// Retorna o valor do boleto. Se já estiver vencido na data de referência,
    /// aplica o juros total do banco (sem cálculo proporcional por dias).
    /// </summary>
    public decimal CalcularValorAtualizado(DateOnly dataReferencia)
    {
        if (!EstaVencido(dataReferencia))
            return Valor;

        if (Banco is null)
            throw new InvalidOperationException("Banco não carregado para cálculo de juros do boleto.");

        var juros = Valor * (Banco.PercentualJuros / 100m);
        return Math.Round(Valor + juros, 2, MidpointRounding.AwayFromZero);
    }
}
