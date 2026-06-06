using CaseTestQuestor.Domain.Entities;

namespace CaseTestQuestor.Domain.Repositories;

public interface ITokenAcessoRepository
{
    Task Add(TokenAcesso token);
    Task<TokenAcesso?> GetByToken(string token);

    /// <summary>Remove o(s) token(s) atual(is), invalidando o anterior ao gerar um novo.</summary>
    Task RemoveExisting();
}
