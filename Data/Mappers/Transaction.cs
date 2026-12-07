using System.Globalization;
using FinFlow.Domain.Models;

namespace FinFlow.Data.Mappers;

public static class TransactionMapper
{
    public static TransactionRow ToRow(this Transaction transaction)
    {
        string amountText;
        string amount = transaction.Amount.ToString("N2", CultureInfo.InvariantCulture);
        if (transaction.Type == TransactionType.Expense)
            amountText = "-" + amount + " ₽";
        else if (transaction.Type == TransactionType.Income)
            amountText = "+" + amount + " ₽";
        else
            amountText = amount + " ₽";

        string typeText;
        if (transaction.Type == TransactionType.Expense)
            typeText = "Расход";
        else if (transaction.Type == TransactionType.Income)
            typeText = "Доход";
        else
            typeText = "Перевод";

        string subtitle;
        if (transaction.Type == TransactionType.Expense)
            subtitle = transaction.SourceAccount is not null ? transaction.SourceAccount.Name : "";
        else if (transaction.Type == TransactionType.Income)
            subtitle = transaction.TargetAccount is not null ? transaction.TargetAccount.Name : "";
        else
            subtitle = (transaction.TargetAccount is not null) && (transaction.SourceAccount is not null)
                ? $"{transaction.SourceAccount.Name} -> {transaction.TargetAccount.Name}"
                : "";

        return new TransactionRow(
            transaction.Category is not null ? transaction.Category.Name : "Перевод",
            subtitle,
            amountText,
            transaction.Description,
            typeText,
            transaction.Date.ToLocalTime().ToString("dd.MM.yy HH:mm")
        );
    }


    public static List<TransactionRow> ToRows(this List<Transaction> transactions)
    {
        return transactions.Select(ToRow).ToList();
    }
}