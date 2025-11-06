using nmrusanovHW2.Domain.Entities;
using System.Text;

namespace nmrusanovHW2.Infrastructure.Export;

public class ExportVisitor : BaseDataExporter
{
    public override string FileExtension => ".txt";
    public override string FormatName => "Text";

    public override string Export(IEnumerable<BankAccount> accounts, IEnumerable<Category> categories, IEnumerable<Operation> operations)
    {
        var result = new StringBuilder();
        result.AppendLine("=== HSE BANK DATA EXPORT ===");
        result.AppendLine($"Export Date: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        result.AppendLine();

        result.AppendLine(VisitBankAccounts(accounts));
        result.AppendLine();
        result.AppendLine(VisitCategories(categories));
        result.AppendLine();
        result.AppendLine(VisitOperations(operations));

        return result.ToString();
    }

    protected override string ExportBankAccounts(IEnumerable<BankAccount> accounts)
    {
        var result = new StringBuilder();
        result.AppendLine("=== BANK ACCOUNTS ===");
        result.AppendLine("ID".PadRight(38) + " | " + "Name".PadRight(20) + " | " + "Balance".PadRight(10) + " | " + "Created At");
        result.AppendLine(new string('-', 100));

        foreach (var account in accounts)
        {
            result.AppendLine($"{account.Id} | {account.Name.PadRight(20)} | {account.Balance.ToString().PadRight(10)} | {account.CreatedAt:yyyy-MM-dd}");
        }

        return result.ToString();
    }

    protected override string ExportCategories(IEnumerable<Category> categories)
    {
        var result = new StringBuilder();
        result.AppendLine("=== CATEGORIES ===");
        result.AppendLine("ID".PadRight(38) + " | " + "Type".PadRight(10) + " | " + "Name");
        result.AppendLine(new string('-', 80));

        foreach (var category in categories)
        {
            result.AppendLine($"{category.Id} | {category.Type.ToString().PadRight(10)} | {category.Name}");
        }

        return result.ToString();
    }

    protected override string ExportOperations(IEnumerable<Operation> operations)
    {
        var result = new StringBuilder();
        result.AppendLine("=== OPERATIONS ===");
        result.AppendLine("ID".PadRight(38) + " | " + "Type".PadRight(10) + " | " + "Amount".PadRight(10) + " | " + "Date".PadRight(12) + " | " + "Description");
        result.AppendLine(new string('-', 120));

        foreach (var operation in operations)
        {
            result.AppendLine($"{operation.Id} | {operation.Type.ToString().PadRight(10)} | {operation.Amount.ToString().PadRight(10)} | {operation.Date:yyyy-MM-dd} | {operation.Description ?? "N/A"}");
        }

        return result.ToString();
    }
}
