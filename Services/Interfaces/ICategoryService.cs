using FinFlow.Domain.Models;

namespace FinFlow.Services.Interfaces;

public interface ICategoryService
{
    Task<List<Category>> GetCategoriesAsync(CancellationToken cancellationToken = default);
}