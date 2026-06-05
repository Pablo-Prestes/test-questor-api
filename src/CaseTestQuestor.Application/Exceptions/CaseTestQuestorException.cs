namespace CaseTestQuestor.Application.Exceptions;

/// <summary>
/// Base de todas as exceções de negócio da aplicação.
/// Carrega o status HTTP, um código de erro estável e a lista de detalhes,
/// para o ExceptionFilter montar o ResponseErrorJson de forma uniforme.
/// </summary>
public abstract class CaseTestQuestorException : SystemException
{
    protected CaseTestQuestorException(string message) : base(message)
    {
    }

    public abstract int StatusCode { get; }
    public abstract string ErrorCode { get; }
    public abstract IList<string> GetErrors();
}
