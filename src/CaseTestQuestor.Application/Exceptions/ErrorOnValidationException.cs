namespace CaseTestQuestor.Application.Exceptions;

/// <summary>
/// 400 - Falha de validação. Pode carregar VÁRIOS erros de uma vez
/// (ex.: DTO com 4 campos inválidos -> 4 itens em details).
/// </summary>
public class ErrorOnValidationException : CaseTestQuestorException
{
    private readonly IList<string> _errors;

    public ErrorOnValidationException(IList<string> errors)
        : base("Erro de validação. Verifique o campo 'details' para mais informações.")
    {
        _errors = errors;
    }

    public override int StatusCode => 400;
    public override string ErrorCode => "VALIDATION_FAILED";
    public override IList<string> GetErrors() => _errors;
}
