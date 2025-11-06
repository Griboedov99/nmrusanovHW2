using Microsoft.Extensions.DependencyInjection;
using nmrusanovHW2.Application.Factories;
using nmrusanovHW2.Domain.Interfaces.Repositories;

namespace nmrusanovHW2.Infrastructure.Import
{
    public class ImporterFactory
    {
        private readonly IServiceProvider _serviceProvider;

        public ImporterFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public IDataImporter CreateImporter(string filePath)
        {
            var extension = Path.GetExtension(filePath).ToLower();

            return extension switch
            {
                ".csv" => CreateCsvImporter(),
                ".json" => CreateJsonImporter(),
                ".yaml" or ".yml" => CreateYamlImporter(),
                _ => throw new ArgumentException($"Unsupported file format: {extension}")
            };
        }

        public IEnumerable<IDataImporter> GetAllImporters()
        {
            return new IDataImporter[]
            {
                CreateCsvImporter(),
                CreateJsonImporter(),
                CreateYamlImporter()
            };
        }

        private CsvImporter CreateCsvImporter()
        {
            return new CsvImporter(
                _serviceProvider.GetRequiredService<IBankAccountRepository>(),
                _serviceProvider.GetRequiredService<ICategoryRepository>(),
                _serviceProvider.GetRequiredService<IOperationRepository>(),
                _serviceProvider.GetRequiredService<IBankAccountFactory>(),
                _serviceProvider.GetRequiredService<ICategoryFactory>(),
                _serviceProvider.GetRequiredService<IOperationFactory>());
        }

        private JsonImporter CreateJsonImporter()
        {
            return new JsonImporter(
                _serviceProvider.GetRequiredService<IBankAccountRepository>(),
                _serviceProvider.GetRequiredService<ICategoryRepository>(),
                _serviceProvider.GetRequiredService<IOperationRepository>(),
                _serviceProvider.GetRequiredService<IBankAccountFactory>(),
                _serviceProvider.GetRequiredService<ICategoryFactory>(),
                _serviceProvider.GetRequiredService<IOperationFactory>());
        }

        private YamlImporter CreateYamlImporter()
        {
            return new YamlImporter(
                _serviceProvider.GetRequiredService<IBankAccountRepository>(),
                _serviceProvider.GetRequiredService<ICategoryRepository>(),
                _serviceProvider.GetRequiredService<IOperationRepository>(),
                _serviceProvider.GetRequiredService<IBankAccountFactory>(),
                _serviceProvider.GetRequiredService<ICategoryFactory>(),
                _serviceProvider.GetRequiredService<IOperationFactory>());
        }
    }
}
