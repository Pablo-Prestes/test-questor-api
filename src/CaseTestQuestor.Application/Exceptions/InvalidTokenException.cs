namespace CaseTestQuestor.Application.Exceptions;

/// <summary>
/// 401 - Token de acesso ausente, inválido (ex.: já substituído por um novo) ou expirado.
/// </summary>
public class InvalidTokenException : CaseTestQuestorException
{
    public InvalidTokenException(string message) : base(message)
    {
    }

    public override int StatusCode => 401;
    public override string ErrorCode => "INVALID_TOKEN";
    public override IList<string> GetErrors() => new List<string>();
}
