using System.Globalization;
using FinFlow.Domain.Models;

namespace FinFlow.Data.Mappers;

public static class BudgetProgressMapper
{
    public static BudgetRow ToRow(this BudgetProgress budget)
    {
        string limitText = budget.Limit.ToString("N2", CultureInfo.InvariantCulture) + " ₽";

        if (budget.Limit <= 0)
            throw new ArgumentOutOfRangeException(nameof(budget.Limit));

        decimal percentage = (budget.Spent / budget.Limit) * 100;
        string left = Math.Abs(budget.Limit - budget.Spent).ToString("N2", CultureInfo.InvariantCulture) + " ₽";

        string comment;
        BudgetStatus status;
        if (percentage < 70)
        {
            comment = "Осталось " + left;
            status = BudgetStatus.Normal;
        }
        else if (percentage >= 70 && percentage < 100)
        {
            comment = "Осталось " + left;
            status = BudgetStatus.Warning;
        }
        else if
            (budget.Spent ==
             budget.Limit) // тут сравниваю деньги потомучто decimal может быть не ровно 100, бывают проблемы с округлением
        {
            comment = "Лимит исчерпан";
            status = BudgetStatus.Exceeded;
        }
        else
        {
            comment = "Лимит превышен на " + left;
            status = BudgetStatus.Exceeded;
        }

        string periodText = budget.Period switch
        {
            BudgetPeriod.Week => "Неделя",
            BudgetPeriod.Month => "Месяц",
            BudgetPeriod.Year => "Год",
        };

        return new BudgetRow(
            budget.Id,
            budget.Name,
            budget.AccountName,
            budget.CategoryName,
            limitText,
            Math.Round(Math.Min(100.0, (double)percentage), 2), // округлить чтобы не было длинных дробей
            comment,
            periodText,
            status
        );
    }

    public static List<BudgetRow> ToRows(this List<BudgetProgress> budgets)
    {
        return budgets.Select(x => x.ToRow()).ToList();
    }
}