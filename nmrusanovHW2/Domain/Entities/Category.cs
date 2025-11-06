using nmrusanovHW2.Domain.Enums;

namespace nmrusanovHW2.Domain.Entities;

public class Category
{
    public Guid Id { get; private set; }
    public OperationType Type { get; private set; }
    public string Name { get; private set; }

    private Category() { }

    public Category(OperationType type, string name)
    {
        Id = Guid.NewGuid();
        Type = type;
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }

    // Конструктор для импорта с существующим ID
    public Category(Guid id, OperationType type, string name)
    {
        Id = id;
        Type = type;
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }

    public void UpdateName(string name)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }
}
