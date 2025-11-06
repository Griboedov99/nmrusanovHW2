using nmrusanovHW2.Domain.Entities;

namespace nmrusanovHW2.Infrastructure.Export;

public abstract class BaseDataExporter : IDataExporter
{
    public abstract string FileExtension { get; }
    public abstract string FormatName { get; }

    public abstract string Export(IEnumerable<BankAccount> accounts, IEnumerable<Category> categories, IEnumerable<Operation> operations);

    protected string VisitBankAccounts(IEnumerable<BankAccount> accounts)
    {
        return ExportBankAccounts(accounts);
    }

    protected string VisitCategories(IEnumerable<Category> categories)
    {
        return ExportCategories(categories);
    }

    protected string VisitOperations(IEnumerable<Operation> operations)
    {
        return ExportOperations(operations);
    }

    protected abstract string ExportBankAccounts(IEnumerable<BankAccount> accounts);
    protected abstract string ExportCategories(IEnumerable<Category> categories);
    protected abstract string ExportOperations(IEnumerable<Operation> operations);
}
