namespace CaseTestQuestor.Application.Exceptions;

/// <summary>
/// 404 - Recurso não encontrado (ex.: boleto/banco inexistente).
/// </summary>
public class NotFoundException : CaseTestQuestorException
{
    public NotFoundException(string message) : base(message)
    {
    }

    public override int StatusCode => 404;
    public override string ErrorCode => "RESOURCE_NOT_FOUND";
    public override IList<string> GetErrors() => new List<string>();
}
