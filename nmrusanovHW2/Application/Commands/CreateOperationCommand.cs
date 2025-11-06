using nmrusanovHW2.Application.Facades;
using nmrusanovHW2.Domain.Enums;


namespace nmrusanovHW2.Application.Commands;
public class CreateOperationCommand : ICommand
{
    private readonly OperationFacade _facade;
    private readonly OperationType _type;
    private readonly Guid _accountId;
    private readonly decimal _amount;
    private readonly Guid _categoryId;
    private readonly string _description;

    public CreateOperationCommand(OperationFacade facade, OperationType type, Guid accountId,
        decimal amount, Guid categoryId, string description)
    {
        _facade = facade;
        _type = type;
        _accountId = accountId;
        _amount = amount;
        _categoryId = categoryId;
        _description = description;
    }

    public async Task ExecuteAsync()
    {
        await Task.Run(() => _facade.CreateOperation(_type, _accountId, _amount, _categoryId, _description));
    }
}
