using AspNetCoreRateLimit;
using CaseTestQuestor.API.Converters;
using CaseTestQuestor.API.Filters;
using CaseTestQuestor.API.Swagger;
using CaseTestQuestor.Application;
using CaseTestQuestor.Application.Settings;
using CaseTestQuestor.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers(options => options.Filters.Add<ExceptionFilter>())
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new DateOnlyJsonConverter()));

// Desliga o 400 automático do [ApiController] para o nosso ResponseErrorJson sempre prevalecer.
builder.Services.Configure<ApiBehaviorOptions>(options =>
    options.SuppressModelStateInvalidFilter = true);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "CaseTestQuestor API",
        Version = "v1",
        Description = "API de cadastro de **Boletos** e **Bancos** (case técnico). "
                    + "Documentação detalhada por endpoint, com exemplos e contrato de erro padronizado."
    });

    // Swashbuckle no .NET 6 não mapeia DateOnly sozinho; declaramos como string/date.
    options.MapType<DateOnly>(() => new OpenApiSchema { Type = "string", Format = "date" });

    // Carrega a documentação rica (markdown) de cada endpoint, mantendo as controllers limpas.
    options.OperationFilter<EndpointDocumentationOperationFilter>();

    // Botão "Authorize" no Swagger UI para enviar o token de acesso (header Bearer).
    OpenApiSecurityScheme bearerScheme = new()
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        In = ParameterLocation.Header,
        Description = "Token de acesso retornado por POST /api/token (sem o prefixo 'Bearer')."
    };
    options.AddSecurityDefinition("Bearer", bearerScheme);
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Token de acesso: configuração de expiração + o action filter que protege as rotas.
builder.Services.AddSingleton(new TokenSettings
{
    ExpirationMinutes = builder.Configuration.GetValue<int>("Token:ExpirationMinutes")
});
builder.Services.AddScoped<TokenAuthorizationFilter>();

// Rate limiting por IP (AspNetCoreRateLimit) — regras e resposta 429 no appsettings.
builder.Services.AddMemoryCache();
builder.Services.Configure<IpRateLimitOptions>(builder.Configuration.GetSection("IpRateLimiting"));
builder.Services.AddInMemoryRateLimiting();
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();

WebApplication app = builder.Build();

// Aplica as migrations pendentes automaticamente ao conectar no banco.
app.Services.MigrateDatabase();

// Logo no início do pipeline: barra o excedente antes de qualquer processamento.
app.UseIpRateLimiting();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

// Necessário para os testes de integração (WebApplicationFactory) enxergarem a classe Program.
public partial class Program { }
