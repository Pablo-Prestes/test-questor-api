using CaseTestQuestor.Domain.Entities;
using CaseTestQuestor.Domain.Repositories;
using CaseTestQuestor.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CaseTestQuestor.Infrastructure.Repositories;

public class BancoRepository : IBancoRepository
{
    private readonly CaseTestQuestorDbContext _context;

    public BancoRepository(CaseTestQuestorDbContext context) => _context = context;

    public async Task Add(Banco banco) => await _context.Bancos.AddAsync(banco);

    public async Task<IReadOnlyCollection<Banco>> GetAll() =>
        await _context.Bancos.AsNoTracking().ToListAsync();

    public async Task<Banco?> GetByCodigo(string codigo) =>
        await _context.Bancos.AsNoTracking().FirstOrDefaultAsync(b => b.Codigo == codigo);

    public async Task<Banco?> GetById(long id) =>
        await _context.Bancos.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
}
