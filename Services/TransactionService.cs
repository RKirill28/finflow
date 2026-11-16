using FinFlow.Domain.Models;
using FinFlow.Data;
using FinFlow.Services.Interfaces;
using FinFlow.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace FinFlow.Services;

public class TransactionService : ITransactionService
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public TransactionService(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    private async Task IncomeTransaction(Transaction transaction, AppDbContext context)
    {
        if (transaction.TargetAccountId is null)
            throw new TransactionServiceException(
                "Невозможно совершить транзакцию типа Income если TargetAccount не указан");

        if (transaction.CategoryId is null)
            throw new TransactionServiceException(
                "Невозможно совершить транзакцию типа Income если CategoryId не указан");

        Category? category = await context.Categories.Where(category1 => category1.Id == transaction.CategoryId)
            .FirstOrDefaultAsync();
        if (category is null)
            throw new TransactionServiceException(
                "Невозможно совершить транзакцию типа Income если указанной Category не существует");

        if (category.Type != CategoryType.Income)
        {
            throw new TransactionServiceException(
                "Невозможно совершить транзакцию типа Income если у указанной Category не совпадает CategoryType");
        }

        Account? account = await context.Accounts.Where(account1 => account1.Id == transaction.TargetAccountId)
            .FirstOrDefaultAsync();
        if (account is null)
            throw new TransactionServiceException(
                "Невозможно совершить транзакцию типа Income если указанный TargetAccount не существует");
        account.Balance += transaction.Amount;
    }

    private async Task ExpenseTransaction(Transaction transaction, AppDbContext context)
    {
        if (transaction.SourceAccountId is null)
            throw new TransactionServiceException(
                "Невозможно совершить транзакцию типа Expense если SourceAccount не указан");

        if (transaction.CategoryId is null)
            throw new TransactionServiceException(
                "Невозможно совершить транзакцию типа Expense если CategoryId не указан");

        Category? category = await context.Categories.Where(category1 => category1.Id == transaction.CategoryId)
            .FirstOrDefaultAsync();
        if (category is null)
            throw new TransactionServiceException(
                "Невозможно совершить транзакцию типа Expense если указанной Category не существует");

        if (category.Type != CategoryType.Expense)
            throw new TransactionServiceException(
                "Невозможно совершить транзакцию типа Expense если у указанной Category не совпадает CategoryType");

        Account? account = await context.Accounts.Where(account1 => account1.Id == transaction.SourceAccountId)
            .FirstOrDefaultAsync();
        if (account is null)
            throw new TransactionServiceException(
                "Невозможно совершить транзакцию типа Expense если указанный SourceAccount не существует");
        if (account.Balance < transaction.Amount)
            throw new TransactionServiceException(
                "Не достаточно средств для совершения транзакции типа Expense");
        account.Balance -= transaction.Amount;
    }

    private async Task TransferTransaction(Transaction transaction, AppDbContext context)
    {
        if (transaction.SourceAccountId is null || transaction.TargetAccountId is null)
            throw new TransactionServiceException(
                "Невозможно совершить транзакцию типа Transfer если SourceAccount и TargetAccount не указаны");
        if (transaction.SourceAccountId == transaction.TargetAccountId)
            throw new TransactionServiceException(
                "Невозможно совершить транзакцию с одним и тем же SourceAccount и TargetAccount");
        if (transaction.CategoryId is not null)
            throw new TransactionServiceException(
                "Невозможно совершить транзакцию типа Transfer если указан CategoryId");


        Account? sourceAccount = await context.Accounts
            .Where(account1 => account1.Id == transaction.SourceAccountId)
            .FirstOrDefaultAsync();
        if (sourceAccount is null)
            throw new TransactionServiceException(
                "Невозможно совершить транзакцию типа Transfer если указанный SourceAccount не существует");

        if (sourceAccount.Balance < transaction.Amount)
            throw new TransactionServiceException(
                "На SourceAccount не достаточно средств для совершения транзакции типа Transfer");

        Account? targetAccount = await context.Accounts
            .Where(account1 => account1.Id == transaction.TargetAccountId)
            .FirstOrDefaultAsync();
        if (targetAccount is null)
            throw new TransactionServiceException(
                "Невозможно совершить транзакцию типа Transfer если указанный TargetAccount не существует");

        sourceAccount.Balance -= transaction.Amount;
        targetAccount.Balance += transaction.Amount;
    }

    public async Task<Transaction> CreateTransactionAsync(Transaction transaction)
    {
        if (transaction.Amount <= 0)
            throw new TransactionServiceException("Невозможно совершить транзакцию с суммой равной или меньшей нулю");

        await using var context = await _contextFactory.CreateDbContextAsync();
        if (transaction.Type == TransactionType.Income)
        {
            await IncomeTransaction(transaction, context);
        }
        else if (transaction.Type == TransactionType.Expense)
        {
            await ExpenseTransaction(transaction, context);
        }
        else
        {
            await TransferTransaction(transaction, context);
        }

        transaction.Date = transaction.Date.ToUniversalTime();
        await context.Transactions.AddAsync(transaction);
        await context.SaveChangesAsync();
        return transaction;
    }


    public async Task<List<Transaction>> GetRecentAsync(int count, TransactionType? type = null,
        CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var query = context.Transactions.AsNoTracking();
        if (type is not null)
            query = query.Where(x => x.Type == type);

        return await query
            .OrderByDescending(x => x.Date)
            .ThenByDescending(x => x.Id)
            .Include(x => x.SourceAccount)
            .Include(x => x.TargetAccount)
            .Include(x => x.Category)
            .Take(count).ToListAsync(cancellationToken);
    }

    public async Task<IOrderedEnumerable<CategoryExpense>> GetExpenseSum(DateTime fromUtc, DateTime toUtc,
        CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        // тут кароче GroupBy разбивает как бы все по категориям - корзинам, в каждом из которых ее транзакции
        // x.SourceAccount!.IsPersonal - восклицательный знак здесь это указание компилятору, чтобы он верил что SourceAccount != null
        return (await context.Transactions.AsNoTracking()
            .Where(x => x.Type == TransactionType.Expense && x.Date >= fromUtc && x.Date <= toUtc && x.SourceAccount!.IsPersonal)
            .GroupBy(x => new { x.Category!.Name, x.Category.Color })
            .Select(g => new CategoryExpense(g.Key.Name, g.Key.Color, g.Sum(t => t.Amount)))
            .ToListAsync(cancellationToken)).OrderByDescending(x => x.Total);
    }

    public async Task<IOrderedEnumerable<DailyExpense>> GetExpensesByDay(DateTime fromUtc, DateTime toUtc,
        CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        // Тут кароче делаем Group by уже в памяти, потомучто в постгресе время по utc,
        // и если была трата в 1:00, то по моему локальному времени она будет считаться как вчера
        return (await context.Transactions.AsNoTracking()
                .Where(x => x.Type == TransactionType.Expense && x.Date >= fromUtc && x.Date <= toUtc &&
                            x.SourceAccount!.IsPersonal)
                .Select(x => new { x.Date, x.Amount }).ToListAsync(cancellationToken))
            .GroupBy(x => x.Date.ToLocalTime().Date)
            .Select(g => new DailyExpense(g.Key.Date, g.Sum(t => t.Amount)))
            .OrderBy(x => x.Day);
    }
}