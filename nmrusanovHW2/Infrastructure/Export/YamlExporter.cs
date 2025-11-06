using nmrusanovHW2.Domain.Entities;
using System.Text;

namespace nmrusanovHW2.Infrastructure.Export;

public class YamlExporter : BaseDataExporter
{
    public override string FileExtension => ".yaml";
    public override string FormatName => "YAML";

    public override string Export(IEnumerable<BankAccount> accounts, IEnumerable<Category> categories, IEnumerable<Operation> operations)
    {
        var result = new StringBuilder();

        result.AppendLine("# HSE Bank Data Export");
        result.AppendLine($"export_date: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}");
        result.AppendLine($"total_accounts: {accounts.Count()}");
        result.AppendLine($"total_categories: {categories.Count()}");
        result.AppendLine($"total_operations: {operations.Count()}");
        result.AppendLine();

        result.AppendLine("bank_accounts:");
        result.Append(VisitBankAccounts(accounts));
        result.AppendLine();

        result.AppendLine("categories:");
        result.Append(VisitCategories(categories));
        result.AppendLine();

        result.AppendLine("operations:");
        result.Append(VisitOperations(operations));

        return result.ToString();
    }

    protected override string ExportBankAccounts(IEnumerable<BankAccount> accounts)
    {
        var result = new StringBuilder();
        var first = true;

        foreach (var account in accounts)
        {
            if (!first) result.AppendLine();
            result.AppendLine($"  - id: {account.Id}");
            result.AppendLine($"    name: \"{EscapeYaml(account.Name)}\"");
            result.AppendLine($"    balance: {account.Balance}");
            result.AppendLine($"    created_at: {account.CreatedAt:yyyy-MM-dd HH:mm:ss}");
            first = false;
        }

        return result.ToString();
    }

    protected override string ExportCategories(IEnumerable<Category> categories)
    {
        var result = new StringBuilder();
        var first = true;

        foreach (var category in categories)
        {
            if (!first) result.AppendLine();
            result.AppendLine($"  - id: {category.Id}");
            result.AppendLine($"    type: {category.Type}");
            result.AppendLine($"    name: \"{EscapeYaml(category.Name)}\"");
            first = false;
        }

        return result.ToString();
    }

    protected override string ExportOperations(IEnumerable<Operation> operations)
    {
        var result = new StringBuilder();
        var first = true;

        foreach (var operation in operations)
        {
            if (!first) result.AppendLine();
            result.AppendLine($"  - id: {operation.Id}");
            result.AppendLine($"    type: {operation.Type}");
            result.AppendLine($"    bank_account_id: {operation.BankAccountId}");
            result.AppendLine($"    amount: {operation.Amount}");
            result.AppendLine($"    date: {operation.Date:yyyy-MM-dd HH:mm:ss}");
            result.AppendLine($"    description: \"{EscapeYaml(operation.Description ?? "")}\"");
            result.AppendLine($"    category_id: {operation.CategoryId}");
            first = false;
        }

        return result.ToString();
    }

    private string EscapeYaml(string value)
    {
        if (string.IsNullOrEmpty(value)) return "";

        // Экранирование специальных символов в YAML
        return value.Replace("\"", "\\\"")
                   .Replace("\n", "\\n")
                   .Replace("\r", "\\r")
                   .Replace("\t", "\\t");
    }
}
