namespace CaseTestQuestor.Application.Exceptions;

/// <summary>
/// 409 - Conflito (ex.: já existe um banco com o mesmo código).
/// A mensagem específica vai no campo "message"; "details" fica omitido.
/// </summary>
public class ConflictException : CaseTestQuestorException
{
    private readonly string _code;

    public ConflictException(string message, string code = "CONFLICT") : base(message)
    {
        _code = code;
    }

    public override int StatusCode => 409;
    public override string ErrorCode => _code;
    public override IList<string> GetErrors() => new List<string>();
}
