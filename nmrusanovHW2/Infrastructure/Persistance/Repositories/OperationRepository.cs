using nmrusanovHW2.Domain.Entities;
using nmrusanovHW2.Domain.Interfaces.Repositories;

namespace nmrusanovHW2.Infrastructure.Persistance.Repositories;

public class OperationRepository : IOperationRepository
{
    private readonly List<Operation> _operations = new();

    public Operation GetById(Guid id) => _operations.FirstOrDefault(o => o.Id == id);
    public IEnumerable<Operation> GetAll() => _operations;

    public IEnumerable<Operation> GetByAccountId(Guid accountId) =>
        _operations.Where(o => o.BankAccountId == accountId);

    public IEnumerable<Operation> GetByDateRange(DateTime startDate, DateTime endDate) =>
        _operations.Where(o => o.Date >= startDate && o.Date <= endDate);

    public IEnumerable<Operation> GetByCategoryId(Guid categoryId) =>
        _operations.Where(o => o.CategoryId == categoryId);

    public void Add(Operation operation)
    {
        _operations.Add(operation);
    }

    public void Update(Operation operation)
    {
        var existing = GetById(operation.Id);
        if (existing != null)
        {
            _operations.Remove(existing);
            _operations.Add(operation);
        }
    }

    public void Delete(Guid id)
    {
        var operation = GetById(id);
        if (operation != null)
            _operations.Remove(operation);
    }
}
