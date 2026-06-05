using CaseTestQuestor.Domain.Entities;

namespace CaseTestQuestor.Domain.Repositories;

public interface IBoletoRepository
{
    Task Add(Boleto boleto);
    Task<Boleto?> GetById(long id); // inclui o Banco para cálculo de juros
}
