namespace CaseTestQuestor.Domain.Entities;

public class Banco : EntityBase
{
    public string Nome { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public decimal PercentualJuros { get; set; }

    public ICollection<Boleto> Boletos { get; set; } = new List<Boleto>();
}
