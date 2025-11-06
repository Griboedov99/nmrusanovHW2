using nmrusanovHW2.Domain.Entities;
using System.Text;

namespace nmrusanovHW2.Infrastructure.Export;

public class CsvExporter : BaseDataExporter
{
    public override string FileExtension => ".csv";
    public override string FormatName => "CSV";

    public override string Export(IEnumerable<BankAccount> accounts, IEnumerable<Category> categories, IEnumerable<Operation> operations)
    {
        var result = new StringBuilder();

        result.AppendLine("=== BANK ACCOUNTS ===");
        result.AppendLine(VisitBankAccounts(accounts));
        result.AppendLine();

        result.AppendLine("=== CATEGORIES ===");
        result.AppendLine(VisitCategories(categories));
        result.AppendLine();

        result.AppendLine("=== OPERATIONS ===");
        result.AppendLine(VisitOperations(operations));

        return result.ToString();
    }

    protected override string ExportBankAccounts(IEnumerable<BankAccount> accounts)
    {
        var result = new StringBuilder();
        result.AppendLine("Id,Name,Balance,CreatedAt");

        foreach (var account in accounts)
        {
            result.AppendLine($"{account.Id},{EscapeCsv(account.Name)},{account.Balance},{account.CreatedAt:yyyy-MM-dd HH:mm:ss}");
        }

        return result.ToString();
    }

    protected override string ExportCategories(IEnumerable<Category> categories)
    {
        var result = new StringBuilder();
        result.AppendLine("Id,Type,Name");

        foreach (var category in categories)
        {
            result.AppendLine($"{category.Id},{category.Type},{EscapeCsv(category.Name)}");
        }

        return result.ToString();
    }

    protected override string ExportOperations(IEnumerable<Operation> operations)
    {
        var result = new StringBuilder();
        result.AppendLine("Id,Type,BankAccountId,Amount,Date,Description,CategoryId");

        foreach (var operation in operations)
        {
            result.AppendLine($"{operation.Id},{operation.Type},{operation.BankAccountId},{operation.Amount},{operation.Date:yyyy-MM-dd HH:mm:ss},{EscapeCsv(operation.Description ?? "")},{operation.CategoryId}");
        }

        return result.ToString();
    }

    private string EscapeCsv(string value)
    {
        if (string.IsNullOrEmpty(value)) return "";

        if (value.Contains(",") || value.Contains("\"") || value.Contains("\n") || value.Contains("\r"))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }

        return value;
    }
}
