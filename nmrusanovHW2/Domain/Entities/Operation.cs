using nmrusanovHW2.Domain.Enums;

namespace nmrusanovHW2.Domain.Entities;

public class Operation
{
    public Guid Id { get; private set; }
    public OperationType Type { get; private set; }
    public Guid BankAccountId { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime Date { get; private set; }
    public string Description { get; private set; }
    public Guid CategoryId { get; private set; }

    private Operation() { }

    public Operation(OperationType type, Guid bankAccountId, decimal amount,
                    Guid categoryId, string description = null)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive");

        Id = Guid.NewGuid();
        Type = type;
        BankAccountId = bankAccountId;
        Amount = amount;
        CategoryId = categoryId;
        Description = description;
        Date = DateTime.UtcNow;
    }

    // Конструктор для импорта с существующим ID и Date
    public Operation(Guid id, OperationType type, Guid bankAccountId, decimal amount,
                    Guid categoryId, DateTime date, string description = null)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive");

        Id = id;
        Type = type;
        BankAccountId = bankAccountId;
        Amount = amount;
        CategoryId = categoryId;
        Description = description;
        Date = date;
    }

    public void UpdateDescription(string description)
    {
        Description = description;
    }
}
