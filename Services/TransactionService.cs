using FinFlow.Domain.Models;
using FinFlow.Data;
using FinFlow.Services.Interfaces;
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
        if (transaction.TargetAccount is null)
            throw new Exception("Невозможно совершить транзакцию типа Income если TargetAccount не указан");

        Account? account = await context.Accounts.Where(account1 => account1.Id == transaction.TargetAccountId)
            .FirstOrDefaultAsync();
        if (account is null)
            throw new Exception(
                "Невозможно совершить транзакцию типа Income если указанный TargetAccount не существует");
        account.Balance += transaction.Amount;
    }

    private async Task ExpenseTransaction(Transaction transaction, AppDbContext context)
    {
        if (transaction.SourceAccount is null)
            throw new Exception("Невозможно совершить транзакцию типа Expense если SourceAccount не указан");
        Account? account = await context.Accounts.Where(account1 => account1.Id == transaction.SourceAccountId)
            .FirstOrDefaultAsync();
        if (account is null)
            throw new Exception(
                "Невозможно совершить транзакцию типа Expense если указанный SourceAccount не существует");
        if (account.Balance < transaction.Amount)
            throw new Exception(
                "Не достаточно средств для совершения транзакции типа Expense");
        account.Balance -= transaction.Amount;
    }

    private async Task TransferTransaction(Transaction transaction, AppDbContext context)
    {
        if (transaction.SourceAccount is null && transaction.TargetAccount is null)
            throw new Exception(
                "Невозможно совершить транзакцию типа Transfer если SourceAccount и TargetAccount не указаны");

        Account? sourceAccount = await context.Accounts
            .Where(account1 => account1.Id == transaction.SourceAccountId)
            .FirstOrDefaultAsync();
        if (sourceAccount is null)
            throw new Exception(
                "Невозможно совершить транзакцию типа Transfer если указанный SourceAccount не существует");
            
        if (sourceAccount.Balance < transaction.Amount)
            throw new Exception(
                "На SourceAccount не достаточно средств для совершения транзакции типа Transfer");

        Account? targetAccount = await context.Accounts
            .Where(account1 => account1.Id == transaction.TargetAccountId)
            .FirstOrDefaultAsync();
        if (targetAccount is null)
            throw new Exception(
                "Невозможно совершить транзакцию типа Transfer если указанный TargetAccount не существует");

        sourceAccount.Balance -= transaction.Amount;
        targetAccount.Balance += transaction.Amount;
    }

    public async Task<Transaction> CreateTransactionAsync(Transaction transaction)
    {
        if (transaction.SourceAccount == transaction.TargetAccount)
            throw new Exception("Невозможно совершить транзакцию с одним и тем же SourceAccount и TargetAccount");

        if (transaction.Amount <= 0)
            throw new Exception("Невозможно совершить транзакцию с суммой равной или меньшей нулю");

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

        await context.Transactions.AddAsync(transaction);
        await context.SaveChangesAsync();
        return transaction;
    }
}