using CaseTestQuestor.Domain.Entities;
using CaseTestQuestor.Domain.Repositories;
using CaseTestQuestor.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CaseTestQuestor.Infrastructure.Repositories;

public class TokenAcessoRepository : ITokenAcessoRepository
{
    private readonly CaseTestQuestorDbContext _context;

    public TokenAcessoRepository(CaseTestQuestorDbContext context) => _context = context;

    public async Task Add(TokenAcesso token) => await _context.TokensAcesso.AddAsync(token);

    public async Task<TokenAcesso?> GetByToken(string token) =>
        await _context.TokensAcesso.AsNoTracking().FirstOrDefaultAsync(t => t.Token == token);

    public async Task RemoveExisting()
    {
        List<TokenAcesso> existing = await _context.TokensAcesso.ToListAsync();
        if (existing.Count > 0)
            _context.TokensAcesso.RemoveRange(existing);
    }
}
