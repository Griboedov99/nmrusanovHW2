using nmrusanovHW2.Domain.Entities;

namespace nmrusanovHW2.Application.Factories;

public interface IBankAccountFactory
{
    BankAccount Create(string name, decimal initialBalance = 0);
    BankAccount CreateForImport(Guid id, string name, decimal balance, DateTime createdAt);
}
