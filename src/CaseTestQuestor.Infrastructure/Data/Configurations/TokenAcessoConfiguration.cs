using CaseTestQuestor.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CaseTestQuestor.Infrastructure.Data.Configurations;

public class TokenAcessoConfiguration : IEntityTypeConfiguration<TokenAcesso>
{
    public void Configure(EntityTypeBuilder<TokenAcesso> builder)
    {
        builder.ToTable("tokens_acesso");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Token)
            .IsRequired()
            .HasMaxLength(128);

        builder.HasIndex(t => t.Token)
            .IsUnique();

        builder.Property(t => t.ExpiraEmUtc)
            .IsRequired()
            .HasColumnType("timestamp with time zone");

        builder.Property(t => t.CriadoEmUtc)
            .IsRequired()
            .HasColumnType("timestamp with time zone");
    }
}
