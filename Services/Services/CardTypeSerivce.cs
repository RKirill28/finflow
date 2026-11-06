using FinFlow.Data;
using FinFlow.Domain.Models;
using FinFlow.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FinFlow.Services;

public class CardTypeService : ICardTypeService
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;
    
    public CardTypeService(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }
    
    public async Task<List<CardType>> GetCardTypesAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.CardTypes.AsNoTracking().ToListAsync();
    }
}