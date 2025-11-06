using nmrusanovHW2.Application.Factories;
using nmrusanovHW2.Domain.Entities;
using nmrusanovHW2.Domain.Interfaces.Repositories;
using nmrusanovHW2.Infrastructure.Import.Models;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace nmrusanovHW2.Infrastructure.Import;

public class YamlImporter : BaseDataImporter
{
    public override string FormatName => "YAML";
    public override string[] SupportedExtensions => new[] { ".yaml", ".yml" };

    public YamlImporter(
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
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .IgnoreUnmatchedProperties()
            .Build();

        var yamlData = deserializer.Deserialize<YamlImportData>(fileContent);

        var importData = new ImportData
        {
            BankAccounts = yamlData.BankAccounts ?? new List<BankAccount>(),
            Categories = yamlData.Categories ?? new List<Category>(),
            Operations = yamlData.Operations ?? new List<Operation>()
        };

        return await Task.FromResult(importData);
    }

    private class YamlImportData
    {
        public List<BankAccount> BankAccounts { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<Operation> Operations { get; set; } = new();
    }
}
