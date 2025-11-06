using nmrusanovHW2.Domain.Entities;

namespace nmrusanovHW2.Application.Factories;

public class BankAccountFactory : IBankAccountFactory
{
    public BankAccount Create(string name, decimal initialBalance = 0)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Account name cannot be empty");

        if (initialBalance < 0)
            throw new ArgumentException("Initial balance cannot be negative");

        return new BankAccount(name, initialBalance);
    }

    public BankAccount CreateForImport(Guid id, string name, decimal balance, DateTime createdAt)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Account name cannot be empty");

        if (balance < 0)
            throw new ArgumentException("Balance cannot be negative");

        return new BankAccount(id, name, balance, createdAt);
    }
}
