using CaseTestQuestor.API.Converters;
using CaseTestQuestor.API.Filters;
using CaseTestQuestor.API.Swagger;
using CaseTestQuestor.Application;
using CaseTestQuestor.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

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
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

// Necessário para os testes de integração (WebApplicationFactory) enxergarem a classe Program.
public partial class Program { }
