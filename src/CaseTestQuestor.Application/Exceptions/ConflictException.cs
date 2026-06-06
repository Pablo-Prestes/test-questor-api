namespace CaseTestQuestor.Application.Exceptions;

/// <summary>
/// 409 - Conflito de estado (ex.: recurso duplicado, ou registro com associações
/// que impedem a operação). A mensagem específica vai em "message"; "details" fica vazio.
/// </summary>
public class ConflictException : CaseTestQuestorException
{
    public ConflictException(string message) : base(message)
    {
    }

    public override int StatusCode => 409;
    public override string ErrorCode => "CONFLICT";
    public override IList<string> GetErrors() => new List<string>();
}
