using nmrusanovHW2.Application.Factories;
using nmrusanovHW2.Domain.Entities;
using nmrusanovHW2.Domain.Interfaces.Repositories;

namespace nmrusanovHW2.Application.Facades;

public class BankAccountFacade
{
    private readonly IBankAccountRepository _repository;
    private readonly IBankAccountFactory _factory;

    public BankAccountFacade(IBankAccountRepository repository, IBankAccountFactory factory)
    {
        _repository = repository;
        _factory = factory;
    }

    public BankAccount CreateAccount(string name, decimal initialBalance = 0)
    {
        var account = _factory.Create(name, initialBalance);
        _repository.Add(account);
        return account;
    }

    public void UpdateAccountName(Guid accountId, string newName)
    {
        var account = _repository.GetById(accountId);
        account.UpdateName(newName);
        _repository.Update(account);
    }

    public void DeleteAccount(Guid accountId)
    {
        _repository.Delete(accountId);
    }

    public BankAccount GetAccount(Guid accountId) => _repository.GetById(accountId);
    public IEnumerable<BankAccount> GetAllAccounts() => _repository.GetAll();
}
