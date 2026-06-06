using System.Collections.Concurrent;
using System.Reflection;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace CaseTestQuestor.API.Swagger;

/// <summary>
/// Lê o atributo [EndpointDoc] de cada action, carrega o markdown embutido correspondente
/// e o injeta como Summary/Description da operação no Swagger.
/// É aqui que a documentação "se vincula" à controller, sem poluí-la.
/// </summary>
public class EndpointDocumentationOperationFilter : IOperationFilter
{
    private static readonly Assembly DocsAssembly = typeof(EndpointDocumentationOperationFilter).Assembly;
    private static readonly ConcurrentDictionary<string, string?> Cache = new();

    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        EndpointDocAttribute? attribute = context.MethodInfo.GetCustomAttribute<EndpointDocAttribute>();
        if (attribute is null)
            return;

        if (!string.IsNullOrWhiteSpace(attribute.Summary))
            operation.Summary = attribute.Summary;

        string? markdown = LoadMarkdown(attribute.DocName);
        if (!string.IsNullOrWhiteSpace(markdown))
            operation.Description = markdown;
    }

    private static string? LoadMarkdown(string docName) =>
        Cache.GetOrAdd(docName, name =>
        {
            string? resourceName = DocsAssembly
                .GetManifestResourceNames()
                .FirstOrDefault(n => n.EndsWith($".{name}.md", StringComparison.OrdinalIgnoreCase));

            if (resourceName is null)
                return null;

            using Stream? stream = DocsAssembly.GetManifestResourceStream(resourceName);
            if (stream is null)
                return null;

            using StreamReader reader = new StreamReader(stream);
            return reader.ReadToEnd();
        });
}
