using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CaseTestQuestor.Infrastructure.Data;

/// <summary>
/// Usado apenas em tempo de design (dotnet ef migrations / database update).
/// Permite gerar migrations sem depender do projeto de inicialização (API).
/// A connection string aqui é só para o design-time; em runtime vale a do appsettings.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<CaseTestQuestorDbContext>
{
    public CaseTestQuestorDbContext CreateDbContext(string[] args)
    {
        DbContextOptions<CaseTestQuestorDbContext> options = new DbContextOptionsBuilder<CaseTestQuestorDbContext>()
            .UseNpgsql("Host=localhost;Port=3310;Database=casetestquestor;Username=postgres;Password=postgres")
            .UseSnakeCaseNamingConvention()
            .Options;

        return new CaseTestQuestorDbContext(options);
    }
}
