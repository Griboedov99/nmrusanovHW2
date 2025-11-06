using nmrusanovHW2.Domain.Entities;
using nmrusanovHW2.Domain.Enums;

namespace nmrusanovHW2.Domain.Interfaces.Repositories;

public interface ICategoryRepository
{
    Category GetById(Guid id);
    IEnumerable<Category> GetAll();
    void Add(Category category);
    void Update(Category category);
    void Delete(Guid id);
    IEnumerable<Category> GetByType(OperationType type);
}
