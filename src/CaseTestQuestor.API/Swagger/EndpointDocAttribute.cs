namespace CaseTestQuestor.API.Swagger;

/// <summary>
/// Vincula uma action à sua documentação (arquivo markdown embutido em Swagger/Docs).
/// Mantém a controller limpa: só uma linha por endpoint.
/// </summary>
/// <example>[EndpointDoc("RegisterBoleto", "Cadastra um novo boleto")]</example>
[AttributeUsage(AttributeTargets.Method)]
public sealed class EndpointDocAttribute : Attribute
{
    /// <summary>Nome do arquivo .md (sem extensão) em Swagger/Docs. Ex.: "RegisterBoleto".</summary>
    public string DocName { get; }

    /// <summary>Resumo curto (aparece no título do endpoint no Swagger UI).</summary>
    public string? Summary { get; }

    public EndpointDocAttribute(string docName, string? summary = null)
    {
        DocName = docName;
        Summary = summary;
    }
}
