namespace CaseTestQuestor.Application.Exceptions;

/// <summary>
/// 400 - Violação de regra de negócio (não é validação de payload).
/// Ex.: valor de campo incompatível com a regra. "details" fica vazio.
/// </summary>
public class BadRequestException : CaseTestQuestorException
{
    public BadRequestException(string message) : base(message)
    {
    }

    public override int StatusCode => 400;
    public override string ErrorCode => "BAD_REQUEST";
    public override IList<string> GetErrors() => new List<string>();
}
