namespace nmrusanovHW2.Domain.Entities;
public class BankAccount
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public decimal Balance { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private BankAccount() { }

    public BankAccount(string name, decimal initialBalance = 0)
    {
        Id = Guid.NewGuid();
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Balance = initialBalance;
        CreatedAt = DateTime.UtcNow;
    }

    // Конструктор для импорта с существующим ID
    public BankAccount(Guid id, string name, decimal balance, DateTime createdAt)
    {
        Id = id;
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Balance = balance;
        CreatedAt = createdAt;
    }

    public void UpdateName(string name)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }

    public void UpdateBalance(decimal newBalance)
    {
        if (newBalance < 0)
            throw new ArgumentException("Balance cannot be negative");
        Balance = newBalance;
    }
}
