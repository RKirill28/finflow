using FinFlow.Data;
using FinFlow.Domain.Exceptions;
using FinFlow.Domain.Models;
using FinFlow.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FinFlow.Services;

public class BudgetService : IBudgetService
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public BudgetService(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    private DateTime GetPeriodStartUtc(BudgetPeriod period)
    {
        // вот тут мы крч период конвертим в дату
        var today = DateTime.Today;
        var res = period switch
        {
            BudgetPeriod.Week => today.AddDays(-6),
            BudgetPeriod.Month => new DateTime(today.Year, today.Month, 1),
            _ => new DateTime(today.Year, 1, 1)
        };
        return res.ToUniversalTime();
    }

    public async Task<List<BudgetProgress>> GetBudgetsAsync(CancellationToken cancellationToken = default)
    {
        // сложный метод зарежьте меня
        // суть в том, что бы на ходу считать прогресс бюджета
        // а не хранить поле прогресса в бд, ибо это неудобно и криво бебебебебебе
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var budgets = await context.Budgets.AsNoTracking()
            .Include(x => x.Category)
            .Include(x => x.Account)
            .ToListAsync(cancellationToken);

        if (budgets.Count == 0)
            return [];

        var categoryIds = budgets.Select(budget => budget.CategoryId).Distinct().ToList();

        // берем все периоды бюджеты и хаваем их DateTime, берем самый младший DateTime
        var minFromUtc = budgets.Min(b => GetPeriodStartUtc(b.Period));
        // это понадобится чтобы в будущем когда нужно будет искать транзакции, которые относятся к бюджетам
        // не брать их все, а только те, что не младше указанно даты
        // в целом тут прикол с этими периодами
        // если период у бюджета например Week, и мы за неделю сделали две транзакции касаемо этого бюджета
        // но потом ничего не покупали, касаемо этого бюджета, недели две, то когда зайдешь на страницу
        // прогресс будет обнулен, это удобно чтобы не создавать каждую неделю тот же самый бюджет

        var transactions = await context.Transactions.AsNoTracking()
            .Where(x => x.Type == TransactionType.Expense)
            .Where(x => x.CategoryId != null && categoryIds.Contains(x.CategoryId.Value))
            .Where(x => x.Date >= minFromUtc)
            // берем только нужные поля
            .Select(x => new
            {
                CategoryId = x.CategoryId!.Value, SourceAccountId = x.SourceAccount!.Id, Amount = x.Amount,
                Date = x.Date,
                IsPersonal = x.SourceAccount!.IsPersonal
            })
            .ToListAsync(cancellationToken);

        return budgets.Select(x => new BudgetProgress(
            x.Id,
            x.Name,
            x.Category!.Name,
            x.Period,
            x.Account?.Name,
            x.Limit,
            transactions.Where(t => t.CategoryId == x.CategoryId && t.Date >= GetPeriodStartUtc(x.Period))
                // тут работает правило
                // если у бюджета не указан счет по которому он работает, то мы считаем только с личных счетов
                // или если у бюджета указан конкретный счет(x.AccountId != null), то считаем только те транзакции,
                // у которых id счета совпадает со счетом бюджета
                .Where(t => x.AccountId != null ? t.SourceAccountId == x.AccountId : t.IsPersonal)
                .Sum(a => a.Amount)
        )).ToList();
    }

    public async Task CreateBudgetAsync(Budget budget, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        budget.Name = budget.Name.Trim();
        if (string.IsNullOrEmpty(budget.Name))
            throw new BudgetServiceException("Имя пустое");

        if (budget.Name.Length > 30)
            throw new BudgetServiceException("Имя должно быть не больше 30 символов");

        if (budget.Limit <= 0)
            throw new BudgetServiceException("Лимит должен быть больше нуля");


        // тут по сути проверяем констрэинт который уже есть, чтобы бд не плевалась неизвестными ошипками
        var b = await context.Budgets.AnyAsync(
            x => x.CategoryId == budget.CategoryId && x.AccountId == budget.AccountId && x.Period == budget.Period,
            cancellationToken);
        if (b)
            throw new BudgetServiceException("Бюджет с такой категорией и счетом уже существует");

        var category = await context.Categories.Where(x => x.Id == budget.CategoryId)
            .FirstOrDefaultAsync(cancellationToken);
        if (category == null)
            throw new BudgetServiceException("Указанной категории не существует");
        if (category.Type != CategoryType.Expense)
            throw new BudgetServiceException("У указанной категории типа не Расход");

        if (budget.AccountId != null)
        {
            var account = await context.Accounts.Where(x => x.Id == budget.AccountId)
                .FirstOrDefaultAsync(cancellationToken);
            if (account == null)
                throw new BudgetServiceException("Указанного счета не существует");
            if (account.IsArchived)
                throw new BudgetServiceException("Указанный счет в архиве");
        }

        await context.Budgets.AddAsync(budget, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteBudgetAsync(int budgetId, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        var budget = await context.Budgets.Where(x => x.Id == budgetId).FirstOrDefaultAsync(cancellationToken);
        if (budget == null)
            throw new BudgetServiceException("Бюджета, который вы пытаетесь удалить, не существует");
        context.Budgets.Remove(budget);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<Budget?> GetBudgetById(int budgetId, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Budgets.Where(x => x.Id == budgetId).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task UpdateBudgetAsync(int budgetId, string name, int? accountId, int categoryId, BudgetPeriod period,
        decimal limit
        ,CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        if (string.IsNullOrEmpty(name))
            throw new BudgetServiceException("Необходимо название для изменения");

        if (limit <= 0)
            throw new BudgetServiceException("Лимит должен быть больше и не равен нулю");

        var budget = await context.Budgets.Where(x => x.Id == budgetId).FirstOrDefaultAsync(cancellationToken);
        if (budget is null)
            throw new BudgetServiceException("Не удалось найти указанный бюджет для изменения");

        if (accountId != null)
        {
            if (await context.Accounts.AnyAsync(x => x.Id == accountId, cancellationToken) == false)
            {
                throw new BudgetServiceException("Не удалось найти указанный счет для изменения бюджета");
            }
        }

        if (await context.Categories.AnyAsync(x => x.Id == categoryId, cancellationToken) == false)
            throw new BudgetServiceException("Не удалось найти указанную категорию для изменения бюджета");

        budget.Name = name.Trim();
        budget.Period = period;
        budget.AccountId = accountId;
        budget.Limit = limit;
        budget.CategoryId = categoryId;

        await context.SaveChangesAsync(cancellationToken);
    }
}