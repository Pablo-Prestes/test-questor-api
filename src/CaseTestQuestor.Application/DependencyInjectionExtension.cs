using System.Reflection;
using CaseTestQuestor.Application.Services.Bancos;
using CaseTestQuestor.Application.Services.Boletos;
using CaseTestQuestor.Application.Services.Tokens;
using FluentValidation;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;

namespace CaseTestQuestor.Application;

public static class DependencyInjectionExtension
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        AddMapster(services);
        AddValidators(services);
        AddServices(services);

        return services;
    }

    private static void AddMapster(IServiceCollection services)
    {
        TypeAdapterConfig config = TypeAdapterConfig.GlobalSettings;
        config.Scan(Assembly.GetExecutingAssembly());

        services.AddSingleton(config);
        services.AddScoped<IMapper, ServiceMapper>();
    }

    private static void AddValidators(IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
    }

    private static void AddServices(IServiceCollection services)
    {
        services.AddScoped<IBancoService, BancoService>();
        services.AddScoped<IBoletoService, BoletoService>();
        services.AddScoped<ITokenService, TokenService>();
    }
}
