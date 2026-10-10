using System.Collections.Frozen;
using FinFlow.Data;
using FinFlow.Domain.Models;
using FinFlow.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FinFlow.Services;

public class AccountService : IAccountService
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;
    
    public AccountService(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<Account>> GetAccountsAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Accounts.AsNoTracking().ToListAsync();
    }

    public async Task<decimal> GetTotalBalanceAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Accounts.SumAsync(a => a.Balance, cancellationToken);
    }

    public async Task<decimal> GetBalanceByTypeAsync(AccountType type)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Accounts.Where(a => a.Type == type).Select(a => a.Balance).FirstOrDefaultAsync();
    }
    
    public async Task<Account?> GetAccountByTypeAsync(AccountType type)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Accounts.Where(a => a.Type == type).FirstOrDefaultAsync();
    }

    public async Task<bool> HasAccountByTypeAsync(AccountType type)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Accounts.AnyAsync(a => a.Type == type);
    }
}