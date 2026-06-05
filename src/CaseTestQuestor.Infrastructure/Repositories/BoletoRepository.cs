using CaseTestQuestor.Domain.Entities;
using CaseTestQuestor.Domain.Repositories;
using CaseTestQuestor.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CaseTestQuestor.Infrastructure.Repositories;

public class BoletoRepository : IBoletoRepository
{
    private readonly CaseTestQuestorDbContext _context;

    public BoletoRepository(CaseTestQuestorDbContext context) => _context = context;

    public async Task Add(Boleto boleto) => await _context.Boletos.AddAsync(boleto);

    public async Task<Boleto?> GetById(long id) =>
        await _context.Boletos
            .AsNoTracking()
            .Include(b => b.Banco)
            .FirstOrDefaultAsync(b => b.Id == id);
}
