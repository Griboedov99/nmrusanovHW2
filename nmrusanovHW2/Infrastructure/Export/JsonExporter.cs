using nmrusanovHW2.Domain.Entities;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace nmrusanovHW2.Infrastructure.Export;

public class JsonExporter : BaseDataExporter
{
    public override string FileExtension => ".json";
    public override string FormatName => "JSON";

    public override string Export(IEnumerable<BankAccount> accounts, IEnumerable<Category> categories, IEnumerable<Operation> operations)
    {
        var exportData = new ExportData
        {
            BankAccounts = accounts.ToList(),
            Categories = categories.ToList(),
            Operations = operations.ToList(),
            ExportDate = DateTime.UtcNow,
            TotalAccounts = accounts.Count(),
            TotalCategories = categories.Count(),
            TotalOperations = operations.Count()
        };

        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters = { new JsonStringEnumConverter() }
        };

        return JsonSerializer.Serialize(exportData, options);
    }

    protected override string ExportBankAccounts(IEnumerable<BankAccount> accounts)
    {
        return JsonSerializer.Serialize(accounts, new JsonSerializerOptions { WriteIndented = true });
    }

    protected override string ExportCategories(IEnumerable<Category> categories)
    {
        return JsonSerializer.Serialize(categories, new JsonSerializerOptions { WriteIndented = true });
    }

    protected override string ExportOperations(IEnumerable<Operation> operations)
    {
        return JsonSerializer.Serialize(operations, new JsonSerializerOptions { WriteIndented = true });
    }

    private class ExportData
    {
        public List<BankAccount> BankAccounts { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<Operation> Operations { get; set; } = new();
        public DateTime ExportDate { get; set; }
        public int TotalAccounts { get; set; }
        public int TotalCategories { get; set; }
        public int TotalOperations { get; set; }
    }
}
