using nmrusanovHW2.Domain.Entities;

namespace nmrusanovHW2.Domain.Interfaces.Repositories;

public interface IBankAccountRepository
{
    BankAccount GetById(Guid id);
    IEnumerable<BankAccount> GetAll();
    void Add(BankAccount account);
    void Update(BankAccount account);
    void Delete(Guid id);
}
