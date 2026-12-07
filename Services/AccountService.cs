using System.CodeDom;
using FinFlow.Data;
using FinFlow.Domain.Exceptions;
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

    public async Task<List<Account>> GetUnarchivedAccountsAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Accounts.AsNoTracking().Where(x => x.IsArchived == false).ToListAsync();
    }

    public async Task<List<Account>> GetAccountsByPersonalAsync(bool isPersonal,
        CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Accounts.AsNoTracking().Where(a => a.IsPersonal == isPersonal && a.IsArchived == false)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Account>> GetAccountsByTypeAsync(AccountType type,
        CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Accounts.Include(x => x.CardType).Where(a => a.Type == type && a.IsArchived == false)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<decimal> GetTotalBalanceAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Accounts.Where(a => a.IsPersonal == true && a.IsArchived == false)
            .SumAsync(a => a.Balance, cancellationToken);
    }

    // Метод возвращает decimal даже если счета нет
    public async Task<decimal> GetBalanceByTypeAsync(AccountType type, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Accounts.Where(a => a.Type == type && a.IsArchived == false).Select(a => a.Balance)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Account?> GetAccountByTypeAsync(AccountType type, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Accounts.Where(a => a.Type == type && a.IsArchived == false)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> HasAccountByTypeAsync(AccountType type, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Accounts.AnyAsync(a => a.Type == type && a.IsArchived == false, cancellationToken);
    }

    // Создаем счет
    public async Task<int> CreateAccountAsync(Account account)
    {
        if (string.IsNullOrWhiteSpace(account.Name))
            throw new AccountServiceException("Необходимо указать название счета");

        if ((account.Type == AccountType.Card || account.Type == AccountType.Credit) && account.CardTypeId == null)
            throw new AccountServiceException("Нельзя создать счет с карточным типом и без типа карты");

        await using var context = await _contextFactory.CreateDbContextAsync();

        if (account.Type == AccountType.Cash || account.Type == AccountType.Investment)
        {
            if (await context.Accounts.AnyAsync(x =>
                    x.Type == account.Type && x.IsArchived == false))
                throw new AccountServiceException(
                    "Инвестиционный счет или с наличными уже существует, нельзя создать таких два");
        }

        account.Name = account.Name.Trim();
        var newAccount = await context.Accounts.AddAsync(account);
        await context.SaveChangesAsync();
        return newAccount.Entity.Id;
    }

    public async Task SetArchivedAsync(int accountId)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var account = await context.Accounts.Where(x => x.Id == accountId).FirstOrDefaultAsync();

        if (account is null)
            throw new AccountServiceException("Указанного счета не существует");

        if (account.IsArchived)
            throw new AccountServiceException("Указанный счет уже архивирован");

        account.IsArchived = true;
        await context.SaveChangesAsync();
    }

    public async Task SetUnarchivedAsync(int accountId)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var account = await context.Accounts.Where(x => x.Id == accountId).FirstOrDefaultAsync();
        if (account is null)
            throw new AccountServiceException("Указанного счета не существует");
        if (account.IsArchived == false)
            throw new AccountServiceException("Указанный счет уже разархивирован");
        if (account.Type == AccountType.Cash || account.Type == AccountType.Investment)
        {
            if (await context.Accounts.AnyAsync(x =>
                    x.Type == account.Type && x.IsArchived == false))
                throw new AccountServiceException(
                    "Один счет уже есть(инвестиционный или наличные), заархивируйте его, чтобы разархивировать этот");
        }

        account.IsArchived = false;
        await context.SaveChangesAsync();
    }

    public async Task<Account?> GetAccountByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Accounts.Where(x => x.Id == id).Include(x => x.CardType).AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task UpdateAccountAsync(int id, string name, bool isPersonal, AccountType type, int? cardTypeId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new AccountServiceException("Необходимо указать название счета");

        if ((type == AccountType.Card || type == AccountType.Credit) && cardTypeId == null)
            throw new AccountServiceException("Нельзя создать счет с карточным типом и без типа карты");

        await using var context = await _contextFactory.CreateDbContextAsync();
        var account = await context.Accounts.Where(x => x.Id == id).FirstOrDefaultAsync();
        if (account is null)
            throw new AccountServiceException("Не удалось найти указанный счет для изменения");

        if (type == AccountType.Cash || type == AccountType.Investment)
        {
            if (await context.Accounts.AnyAsync(x => x.Type == type && x.IsArchived == false && x.Id != id))
                throw new AccountServiceException(
                    "Инвестиционный или счет с наличными уже существует, нельзя создать таких два. Вы можете заархивировать другой, чтобы создать второй");
        }

        account.Name = name.Trim();
        account.IsPersonal = isPersonal;
        account.Type = type;
        account.CardTypeId = type == AccountType.Card || type == AccountType.Credit ? cardTypeId : null;

        await context.SaveChangesAsync();
    }
}