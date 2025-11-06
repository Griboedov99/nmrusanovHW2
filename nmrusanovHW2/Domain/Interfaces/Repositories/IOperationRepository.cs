using nmrusanovHW2.Domain.Entities;

namespace nmrusanovHW2.Domain.Interfaces.Repositories;
public interface IOperationRepository
{
    Operation GetById(Guid id);
    IEnumerable<Operation> GetAll();
    void Add(Operation operation);
    void Update(Operation operation);
    void Delete(Guid id);
    IEnumerable<Operation> GetByAccountId(Guid accountId);
    IEnumerable<Operation> GetByDateRange(DateTime startDate, DateTime endDate);
    IEnumerable<Operation> GetByCategoryId(Guid categoryId);
}
