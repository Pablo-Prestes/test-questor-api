using CaseTestQuestor.Domain.Repositories;
using CaseTestQuestor.Infrastructure.Data;
using CaseTestQuestor.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CaseTestQuestor.Infrastructure;

public static class DependencyInjectionExtension
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        string? connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<CaseTestQuestorDbContext>(options =>
            options.UseNpgsql(connectionString)
                   .UseSnakeCaseNamingConvention());

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IBancoRepository, BancoRepository>();
        services.AddScoped<IBoletoRepository, BoletoRepository>();
        services.AddScoped<ITokenAcessoRepository, TokenAcessoRepository>();

        return services;
    }
}
