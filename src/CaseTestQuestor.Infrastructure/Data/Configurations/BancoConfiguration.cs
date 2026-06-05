using CaseTestQuestor.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CaseTestQuestor.Infrastructure.Data.Configurations;

public class BancoConfiguration : IEntityTypeConfiguration<Banco>
{
    public void Configure(EntityTypeBuilder<Banco> builder)
    {
        builder.ToTable("bancos");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Nome)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(b => b.Codigo)
            .IsRequired()
            .HasMaxLength(10);

        builder.HasIndex(b => b.Codigo)
            .IsUnique();

        builder.Property(b => b.PercentualJuros)
            .IsRequired()
            .HasColumnType("numeric(5,2)");
    }
}
