namespace nmrusanovHW2.Infrastructure.Import;

public interface IDataImporter
{
    Task<ImportResult> ImportAsync(string filePath);
    string FormatName { get; }
    string[] SupportedExtensions { get; }
}

public class ImportResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int AccountsImported { get; set; }
    public int CategoriesImported { get; set; }
    public int OperationsImported { get; set; }
    public List<string> Errors { get; set; } = new List<string>();
}
