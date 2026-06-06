using CaseTestQuestor.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CaseTestQuestor.Infrastructure.Data;

public class CaseTestQuestorDbContext : DbContext
{
    public CaseTestQuestorDbContext(DbContextOptions<CaseTestQuestorDbContext> options)
        : base(options)
    {
    }

    public DbSet<Banco> Bancos => Set<Banco>();
    public DbSet<Boleto> Boletos => Set<Boleto>();
    public DbSet<TokenAcesso> TokensAcesso => Set<TokenAcesso>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CaseTestQuestorDbContext).Assembly);
    }
}
