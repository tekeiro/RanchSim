

using System;
using System.Collections.Generic;

public class EconomicsSystem
{
    private ulong idSequence = 0;
    private List<Transaction> transactions = new();
    
    public int Money {get; private set;} = 0;
    public IReadOnlyList<Transaction> Transactions => transactions.AsReadOnly();

    public event Action<int> MoneyChanged;

    public EconomicsSystem(int money = 0)
    {
        Reset(money);
    }

    public void Reset(int money)
    {
        idSequence = 0;
        transactions.Clear();
        Money = money;
        MoneyChanged?.Invoke(money);
    }

    public bool TryOutcome(TransactionAction action, int amount)
    {
        return amount <= Money;
    }

    public Transaction AddOutcome(TransactionAction action, GameTimestamp time, int amount)
    {
        Money -= amount;
        idSequence ++;
        var transaction = new Transaction(idSequence, time, TransactionType.OUTCOME,
            action, amount);
        transactions.Add(transaction);
        MoneyChanged?.Invoke(Money);
        return transaction;
    }

    public Transaction AddIncome(TransactionAction action, GameTimestamp time, int amount)
    {
        Money += amount;
        idSequence ++;
        var transaction = new Transaction(idSequence, time, TransactionType.INCOME,
            action, amount);
        transactions.Add(transaction);
        MoneyChanged?.Invoke(Money);
        return transaction;
    }

}