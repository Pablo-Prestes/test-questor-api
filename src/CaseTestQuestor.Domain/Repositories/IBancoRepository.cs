using CaseTestQuestor.Domain.Entities;

namespace CaseTestQuestor.Domain.Repositories;

public interface IBancoRepository
{
    Task Add(Banco banco);
    Task<IReadOnlyCollection<Banco>> GetAll();
    Task<Banco?> GetByCodigo(string codigo);
    Task<Banco?> GetById(long id);
}
