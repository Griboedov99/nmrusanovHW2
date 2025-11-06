using nmrusanovHW2.Application.Factories;
using nmrusanovHW2.Domain.Entities;
using nmrusanovHW2.Domain.Enums;
using nmrusanovHW2.Domain.Interfaces.Repositories;
using nmrusanovHW2.Infrastructure.Import.Models;
using System.Text;

namespace nmrusanovHW2.Infrastructure.Import;

public class CsvImporter : BaseDataImporter
{
    public override string FormatName => "CSV";
    public override string[] SupportedExtensions => new[] { ".csv" };

    public CsvImporter(
        IBankAccountRepository accountRepository,
        ICategoryRepository categoryRepository,
        IOperationRepository operationRepository,
        IBankAccountFactory accountFactory,
        ICategoryFactory categoryFactory,
        IOperationFactory operationFactory)
        : base(accountRepository, categoryRepository, operationRepository, accountFactory, categoryFactory, operationFactory)
    {
    }

    protected override async Task<ImportData> ParseDataAsync(string fileContent)
    {
        var importData = new ImportData();
        var lines = fileContent.Split('\n').Where(line => !string.IsNullOrWhiteSpace(line)).ToArray();

        foreach (var line in lines)
        {
            if (line.StartsWith("===") || string.IsNullOrWhiteSpace(line) || line.StartsWith("Id,"))
                continue;

            var parts = ParseCsvLine(line);

            if (parts.Length >= 3)
            {
                // Определяем тип данных по количеству полей или другим признакам
                if (parts.Length == 4 && (parts[1].Equals("Income", StringComparison.OrdinalIgnoreCase) ||
                    parts[1].Equals("Expense", StringComparison.OrdinalIgnoreCase)))
                {
                    // Category: Id,Type,Name
                    if (Guid.TryParse(parts[0], out var categoryId) &&
                        Enum.TryParse<OperationType>(parts[1], true, out var categoryType))
                    {
                        importData.Categories.Add(new Category(categoryId, categoryType, parts[2]));
                    }
                }
                else if (parts.Length >= 4 && decimal.TryParse(parts[2], out var balance))
                {
                    // Bank Account: Id,Name,Balance,CreatedAt
                    if (Guid.TryParse(parts[0], out var accountId) &&
                        DateTime.TryParse(parts[3], out var createdAt))
                    {
                        importData.BankAccounts.Add(new BankAccount(accountId, parts[1], balance, createdAt));
                    }
                }
                else if (parts.Length >= 6 && decimal.TryParse(parts[3], out var amount))
                {
                    // Operation: Id,Type,BankAccountId,Amount,Date,Description,CategoryId
                    if (Guid.TryParse(parts[0], out var operationId) &&
                        Guid.TryParse(parts[2], out var accountId) &&
                        Guid.TryParse(parts[6], out var categoryId) &&
                        Enum.TryParse<OperationType>(parts[1], true, out var operationType) &&
                        DateTime.TryParse(parts[4], out var date))
                    {
                        var description = parts.Length > 5 ? parts[5] : null;
                        importData.Operations.Add(new Operation(operationId, operationType, accountId, amount, categoryId, date, description));
                    }
                }
            }
        }

        return await Task.FromResult(importData);
    }

    private string[] ParseCsvLine(string line)
    {
        var result = new List<string>();
        var inQuotes = false;
        var currentField = new StringBuilder();

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];

            if (c == '"')
            {
                inQuotes = !inQuotes;
            }
            else if (c == ',' && !inQuotes)
            {
                result.Add(currentField.ToString().Trim());
                currentField.Clear();
            }
            else
            {
                currentField.Append(c);
            }
        }

        result.Add(currentField.ToString().Trim());
        return result.ToArray();
    }
}
