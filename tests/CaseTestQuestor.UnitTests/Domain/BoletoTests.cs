using CaseTestQuestor.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace CaseTestQuestor.UnitTests.Domain;

public class BoletoTests
{
    private static Boleto BuildBoleto(decimal value, DateOnly dueDate, decimal? interestRate = null)
    {
        Boleto boleto = new()
        {
            Valor = value,
            DataVencimento = dueDate,
            NomePagador = "Pagador",
            DocumentoPagador = "12345678901",
            NomeBeneficiario = "Beneficiario",
            DocumentoBeneficiario = "12345678000199",
            BancoId = 1
        };

        if (interestRate is not null)
        {
            boleto.Banco = new Banco
            {
                Id = 1,
                Nome = "Banco Teste",
                Codigo = "001",
                PercentualJuros = interestRate.Value
            };
        }

        return boleto;
    }

    [Fact]
    public void EstaVencido_should_be_false_before_due_date()
    {
        Boleto boleto = BuildBoleto(1000m, new DateOnly(2025, 1, 10));

        boleto.EstaVencido(new DateOnly(2025, 1, 9)).Should().BeFalse();
    }

    [Fact]
    public void EstaVencido_should_be_false_on_due_date()
    {
        Boleto boleto = BuildBoleto(1000m, new DateOnly(2025, 1, 10));

        boleto.EstaVencido(new DateOnly(2025, 1, 10)).Should().BeFalse();
    }

    [Fact]
    public void EstaVencido_should_be_true_after_due_date()
    {
        Boleto boleto = BuildBoleto(1000m, new DateOnly(2025, 1, 10));

        boleto.EstaVencido(new DateOnly(2025, 1, 11)).Should().BeTrue();
    }

    [Fact]
    public void CalcularValorAtualizado_should_return_original_value_when_not_overdue()
    {
        Boleto boleto = BuildBoleto(1000m, new DateOnly(2025, 1, 10), interestRate: 2m);

        decimal result = boleto.CalcularValorAtualizado(new DateOnly(2025, 1, 10));

        result.Should().Be(1000m);
    }

    [Fact]
    public void CalcularValorAtualizado_should_apply_full_interest_when_overdue()
    {
        Boleto boleto = BuildBoleto(1000m, new DateOnly(2020, 1, 1), interestRate: 2m);

        decimal result = boleto.CalcularValorAtualizado(new DateOnly(2025, 6, 5));

        result.Should().Be(1020.00m);
    }

    [Fact]
    public void CalcularValorAtualizado_should_compute_one_and_a_half_percent_interest()
    {
        Boleto boleto = BuildBoleto(100m, new DateOnly(2020, 1, 1), interestRate: 1.5m);

        decimal result = boleto.CalcularValorAtualizado(new DateOnly(2025, 6, 5));

        result.Should().Be(101.50m);
    }

    [Fact]
    public void CalcularValorAtualizado_should_round_to_two_decimals()
    {
        // 333.33 + (333.33 * 1%) = 336.6633 -> rounds to 336.66
        Boleto boleto = BuildBoleto(333.33m, new DateOnly(2020, 1, 1), interestRate: 1m);

        decimal result = boleto.CalcularValorAtualizado(new DateOnly(2025, 6, 5));

        result.Should().Be(336.66m);
        decimal.Round(result, 2).Should().Be(result);
    }

    [Fact]
    public void CalcularValorAtualizado_should_throw_when_overdue_without_bank()
    {
        Boleto boleto = BuildBoleto(1000m, new DateOnly(2020, 1, 1)); // no Banco loaded

        Action act = () => boleto.CalcularValorAtualizado(new DateOnly(2025, 6, 5));

        act.Should().Throw<InvalidOperationException>();
    }
}
