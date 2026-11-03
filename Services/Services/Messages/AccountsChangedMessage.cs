namespace FinFlow.Services.Messages;
 
/// <summary>
/// Рассылается, когда счета изменились (создан, удалён, изменился баланс).
/// Данных внутри нет: подписчикам достаточно знать, что надо перечитать из БД.
/// </summary>
public sealed record AccountsChangedMessage;