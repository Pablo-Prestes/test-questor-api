using CaseTestQuestor.Domain.Repositories;

namespace CaseTestQuestor.Infrastructure.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly CaseTestQuestorDbContext _context;

    public UnitOfWork(CaseTestQuestorDbContext context) => _context = context;

    public async Task Commit() => await _context.SaveChangesAsync();
}
