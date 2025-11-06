using nmrusanovHW2.Domain.Entities;

namespace nmrusanovHW2.Infrastructure.Export;

public interface IDataExporter
{
    string Export(IEnumerable<BankAccount> accounts, IEnumerable<Category> categories, IEnumerable<Operation> operations);
    string FileExtension { get; }
    string FormatName { get; }
}
