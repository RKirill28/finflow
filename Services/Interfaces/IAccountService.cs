using FinFlow.Domain.Models;

namespace FinFlow.Services.Interfaces;

public interface IAccountService
{
    Task<List<Account>> GetAccountsAsync();
    public Task<decimal> GetTotalBalanceAsync(CancellationToken cancellationToken = default);
    public Task<decimal> GetBalanceByTypeAsync(AccountType type);
    public Task<Account?> GetAccountByTypeAsync(AccountType type);

    public Task<bool> HasAccountByTypeAsync(AccountType type);
    /*
    Task CreateAccountAsync(Account account);
*/
}