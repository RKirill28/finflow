using System.Globalization;
using FinFlow.Domain.Models;

namespace FinFlow.Data.Mappers;

public static class AccountMapper
{
    public static AccountRow ToRow(this Account account)
    {
        string balance = account.Balance.ToString("N2", CultureInfo.InvariantCulture) + " ₽";
        string isPersonal = account.IsPersonal ? "Личный" : "Не личный";
        return new AccountRow(account.Id, account.Name, balance, isPersonal, account.Type.ToString(), account.IsArchived);
    }

    public static List<AccountRow> ToRows(this List<Account> accounts)
    {
        return accounts.Select(a => a.ToRow()).ToList();
    }
}