namespace nmrusanovHW2.Infrastructure.Export;

public class ExporterFactory
{
    public IDataExporter CreateExporter(ExportFormat format)
    {
        return format switch
        {
            ExportFormat.Csv => new CsvExporter(),
            ExportFormat.Json => new JsonExporter(),
            ExportFormat.Yaml => new YamlExporter(),
            ExportFormat.Text => new ExportVisitor(), // Добавляем текстовый экспортер
            _ => throw new ArgumentException($"Unsupported export format: {format}")
        };
    }

    public IEnumerable<IDataExporter> GetAllExporters()
    {
        return new IDataExporter[]
        {
                new CsvExporter(),
                new JsonExporter(),
                new YamlExporter(),
                new ExportVisitor()
        };
    }
}

public enum ExportFormat
{
    Csv,
    Json,
    Yaml,
    Text
}
