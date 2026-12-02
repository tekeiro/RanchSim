

public readonly record struct Transaction(
    ulong Id,
    GameTimestamp Date,
    TransactionType Type,
    TransactionAction Action,
    int Amount
)
{
    
}