using nmrusanovHW2.Domain.Enums;

namespace nmrusanovHW2.Application.Commands;

public interface ICommandFactory
{
    ICommand CreateCreateAccountCommand(string name, decimal initialBalance);
    ICommand CreateCreateCategoryCommand(OperationType type, string name);
    ICommand CreateCreateOperationCommand(OperationType type, Guid accountId, decimal amount, Guid categoryId, string description);
}
