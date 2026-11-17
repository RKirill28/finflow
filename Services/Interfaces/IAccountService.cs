using FinFlow.Domain.Models;

namespace FinFlow.Services.Interfaces;

public interface IAccountService
{
    Task<List<Account>> GetAccountsAsync();
    Task<List<Account>> GetUnarchivedAccountsAsync();
    Task<List<Account>> GetAccountsByTypeAsync(AccountType type,
        CancellationToken cancellationToken = default);
    Task<List<Account>> GetAccountsByPersonalAsync(bool isPersonal,
        CancellationToken cancellationToken = default);
    public Task<decimal> GetTotalBalanceAsync(CancellationToken cancellationToken = default);
    public Task<decimal> GetBalanceByTypeAsync(AccountType type, CancellationToken cancellationToken = default);
    public Task<Account?> GetAccountByTypeAsync(AccountType type, CancellationToken cancellationToken = default);
    public Task<Account?> GetAccountByIdAsync(int id, CancellationToken cancellationToken = default);
    public Task<bool> HasAccountByTypeAsync(AccountType type, CancellationToken cancellationToken = default);
    public Task<int> CreateAccountAsync(Account account);
    public Task SetArchivedAsync(int accountId);
    public Task SetUnarchivedAsync(int accountId);
    public Task UpdateAccountAsync(int id, string name, bool isPersonal, AccountType type, int? cardTypeId);
}