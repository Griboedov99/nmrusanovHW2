using nmrusanovHW2.Application.Factories;
using nmrusanovHW2.Domain.Interfaces.Repositories;
using nmrusanovHW2.Infrastructure.Import.Models;
using System.Text.Json;

namespace nmrusanovHW2.Infrastructure.Import;

public class JsonImporter : BaseDataImporter
{
    public override string FormatName => "JSON";
    public override string[] SupportedExtensions => new[] { ".json" };

    public JsonImporter(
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
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var importData = JsonSerializer.Deserialize<ImportData>(fileContent, options);

        if (importData == null)
            throw new ArgumentException("Invalid JSON format");

        return await Task.FromResult(importData);
    }
}
