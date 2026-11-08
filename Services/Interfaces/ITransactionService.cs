using FinFlow.Domain.Models; 

namespace FinFlow.Services.Interfaces;

public interface ITransactionService
{
    Task<Transaction> CreateTransactionAsync(Transaction transaction);
}