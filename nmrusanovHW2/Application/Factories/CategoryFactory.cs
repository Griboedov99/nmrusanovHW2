using nmrusanovHW2.Domain.Entities;
using nmrusanovHW2.Domain.Enums;

namespace nmrusanovHW2.Application.Factories;

public class CategoryFactory : ICategoryFactory
{
    public Category Create(OperationType type, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Category name cannot be empty");

        return new Category(type, name);
    }

    public Category CreateForImport(Guid id, OperationType type, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Category name cannot be empty");

        return new Category(id, type, name);
    }
}
