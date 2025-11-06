using nmrusanovHW2.Domain.Entities;
using nmrusanovHW2.Domain.Enums;

namespace nmrusanovHW2.Application.Factories;

public class OperationFactory : IOperationFactory
{
    public Operation Create(OperationType type, Guid bankAccountId, decimal amount, Guid categoryId, string description = null)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive");

        return new Operation(type, bankAccountId, amount, categoryId, description);
    }

    public Operation CreateForImport(Guid id, OperationType type, Guid bankAccountId, decimal amount,
                                   Guid categoryId, DateTime date, string description = null)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive");

        return new Operation(id, type, bankAccountId, amount, categoryId, date, description);
    }
}
