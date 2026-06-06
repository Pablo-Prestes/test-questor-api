using CaseTestQuestor.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CaseTestQuestor.Infrastructure;

public static class DatabaseMigrationExtension
{
    /// <summary>
    /// Aplica as migrations pendentes ao subir a aplicação (cria o banco/tabelas se necessário).
    /// Dispensa rodar 'dotnet ef database update' manualmente.
    /// </summary>
    public static void MigrateDatabase(this IServiceProvider serviceProvider)
    {
        using IServiceScope scope = serviceProvider.CreateScope();
        CaseTestQuestorDbContext context =
            scope.ServiceProvider.GetRequiredService<CaseTestQuestorDbContext>();

        context.Database.Migrate();
    }
}
