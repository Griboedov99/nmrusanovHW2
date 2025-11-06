using nmrusanovHW2.Domain.Entities;
using nmrusanovHW2.Domain.Interfaces.Repositories;
using nmrusanovHW2.Infrastructure.Persistence.Repositories;

namespace nmrusanovHW2.Infrastructure.Persistance;

public class BankAccountRepositoryProxy : IBankAccountRepository
{
    private readonly BankAccountRepository _realRepository;
    private readonly Dictionary<Guid, BankAccount> _cache;

    public BankAccountRepositoryProxy(BankAccountRepository realRepository)
    {
        _realRepository = realRepository;
        _cache = new Dictionary<Guid, BankAccount>();
        LoadCache();
    }

    private void LoadCache()
    {
        foreach (var account in _realRepository.GetAll())
        {
            _cache[account.Id] = account;
        }
    }

    public BankAccount GetById(Guid id)
    {
        if (_cache.TryGetValue(id, out var account))
            return account;

        account = _realRepository.GetById(id);
        if (account != null)
            _cache[id] = account;

        return account;
    }

    public IEnumerable<BankAccount> GetAll() => _cache.Values;

    public void Add(BankAccount account)
    {
        _realRepository.Add(account);
        _cache[account.Id] = account;
    }

    public void Update(BankAccount account)
    {
        _realRepository.Update(account);
        _cache[account.Id] = account;
    }

    public void Delete(Guid id)
    {
        _realRepository.Delete(id);
        _cache.Remove(id);
    }
}