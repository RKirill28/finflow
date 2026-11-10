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

    public async Task<List<Account>> GetAccountsByPersonalAsync(bool isPersonal,
        CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Accounts.AsNoTracking().Where(a => a.IsPersonal == isPersonal)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Account>> GetAccountsByTypeAsync(AccountType type,
        CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Accounts.Where(a => a.Type == type).AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<decimal> GetTotalBalanceAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Accounts.Where(a => a.IsPersonal == true).SumAsync(a => a.Balance, cancellationToken);
    }

    // Метод возвращает decimal даже если счета нет
    public async Task<decimal> GetBalanceByTypeAsync(AccountType type, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Accounts.Where(a => a.Type == type).Select(a => a.Balance).FirstOrDefaultAsync(cancellationToken);
    }
    
    public async Task<Account?> GetAccountByTypeAsync(AccountType type, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Accounts.Where(a => a.Type == type).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> HasAccountByTypeAsync(AccountType type, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Accounts.AnyAsync(a => a.Type == type, cancellationToken);
    }
    
    // Создаем счет
    public async Task<int> CreateAccountAsync(Account account)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var newAccount = await context.Accounts.AddAsync(account);
        await context.SaveChangesAsync();
        return newAccount.Entity.Id;
    }
}