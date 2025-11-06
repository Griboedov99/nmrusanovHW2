using nmrusanovHW2.Domain.Entities;
using nmrusanovHW2.Domain.Interfaces.Repositories;

namespace nmrusanovHW2.Infrastructure.Persistence.Repositories;

public class BankAccountRepository : IBankAccountRepository
{
    private readonly List<BankAccount> _accounts = new();

    public BankAccount GetById(Guid id) => _accounts.FirstOrDefault(a => a.Id == id);
    public IEnumerable<BankAccount> GetAll() => _accounts;

    public void Add(BankAccount account)
    {
        _accounts.Add(account);
    }

    public void Update(BankAccount account)
    {
        var existing = GetById(account.Id);
        if (existing != null)
        {
            _accounts.Remove(existing);
            _accounts.Add(account);
        }
    }

    public void Delete(Guid id)
    {
        var account = GetById(id);
        if (account != null)
            _accounts.Remove(account);
    }
}
