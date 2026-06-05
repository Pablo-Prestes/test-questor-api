using CaseTestQuestor.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CaseTestQuestor.Infrastructure.Data.Configurations;

public class BoletoConfiguration : IEntityTypeConfiguration<Boleto>
{
    public void Configure(EntityTypeBuilder<Boleto> builder)
    {
        builder.ToTable("boletos");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.NomePagador)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(b => b.DocumentoPagador)
            .IsRequired()
            .HasMaxLength(14);

        builder.Property(b => b.NomeBeneficiario)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(b => b.DocumentoBeneficiario)
            .IsRequired()
            .HasMaxLength(14);

        builder.Property(b => b.Valor)
            .IsRequired()
            .HasColumnType("numeric(18,2)");

        builder.Property(b => b.DataVencimento)
            .IsRequired();

        builder.Property(b => b.Observacao)
            .HasMaxLength(500);

        builder.HasOne(b => b.Banco)
            .WithMany(banco => banco.Boletos)
            .HasForeignKey(b => b.BancoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
