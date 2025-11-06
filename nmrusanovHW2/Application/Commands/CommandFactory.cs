using nmrusanovHW2.Application.Facades;
using nmrusanovHW2.Domain.Enums;

namespace nmrusanovHW2.Application.Commands;

public class CommandFactory : ICommandFactory
{
    private readonly BankAccountFacade _accountFacade;
    private readonly CategoryFacade _categoryFacade;
    private readonly OperationFacade _operationFacade;

    public CommandFactory(BankAccountFacade accountFacade, CategoryFacade categoryFacade, OperationFacade operationFacade)
    {
        _accountFacade = accountFacade;
        _categoryFacade = categoryFacade;
        _operationFacade = operationFacade;
    }

    public ICommand CreateCreateAccountCommand(string name, decimal initialBalance)
    {
        return new CreateBankAccountCommand(_accountFacade, name, initialBalance);
    }

    public ICommand CreateCreateCategoryCommand(OperationType type, string name)
    {
        return new CreateCategoryCommand(_categoryFacade, type, name);
    }

    public ICommand CreateCreateOperationCommand(OperationType type, Guid accountId, decimal amount, Guid categoryId, string description)
    {
        return new CreateOperationCommand(_operationFacade, type, accountId, amount, categoryId, description);
    }
}
