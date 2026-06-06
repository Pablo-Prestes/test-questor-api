namespace CaseTestQuestor.Application.Exceptions;

/// <summary>
/// 403 - Usuário autenticado, mas sem permissão para a operação. "details" fica vazio.
/// </summary>
public class ForbiddenException : CaseTestQuestorException
{
    public ForbiddenException(string message) : base(message)
    {
    }

    public override int StatusCode => 403;
    public override string ErrorCode => "FORBIDDEN";
    public override IList<string> GetErrors() => new List<string>();
}
