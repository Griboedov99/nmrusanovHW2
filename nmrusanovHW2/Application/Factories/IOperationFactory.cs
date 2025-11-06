using nmrusanovHW2.Domain.Entities;
using nmrusanovHW2.Domain.Enums;

namespace nmrusanovHW2.Application.Factories;

public interface IOperationFactory
{
    Operation Create(OperationType type, Guid bankAccountId, decimal amount, Guid categoryId, string description = null);
    Operation CreateForImport(Guid id, OperationType type, Guid bankAccountId, decimal amount,
                            Guid categoryId, DateTime date, string description = null);
}
