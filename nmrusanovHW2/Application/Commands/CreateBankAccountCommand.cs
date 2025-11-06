using nmrusanovHW2.Application.Facades;

namespace nmrusanovHW2.Application.Commands;

public class CreateBankAccountCommand : ICommand
{
    private readonly BankAccountFacade _facade;
    private readonly string _name;
    private readonly decimal _initialBalance;

    public CreateBankAccountCommand(BankAccountFacade facade, string name, decimal initialBalance)
    {
        _facade = facade;
        _name = name;
        _initialBalance = initialBalance;
    }

    public async Task ExecuteAsync()
    {
        await Task.Run(() => _facade.CreateAccount(_name, _initialBalance));
    }
}
