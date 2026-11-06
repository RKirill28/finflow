using FinFlow.Domain.Models;

namespace FinFlow.Services.Interfaces;

public interface ICardTypeService
{
    Task<List<CardType>> GetCardTypesAsync();
}