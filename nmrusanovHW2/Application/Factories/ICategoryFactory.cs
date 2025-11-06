using nmrusanovHW2.Domain.Entities;
using nmrusanovHW2.Domain.Enums;

namespace nmrusanovHW2.Application.Factories;

public interface ICategoryFactory
{
    Category Create(OperationType type, string name);
    Category CreateForImport(Guid id, OperationType type, string name);
}
