using nmrusanovHW2.Application.Factories;
using nmrusanovHW2.Domain.Interfaces.Repositories;
using nmrusanovHW2.Infrastructure.Import.Models;

namespace nmrusanovHW2.Infrastructure.Import;

public abstract class BaseDataImporter : IDataImporter
{
    protected readonly IBankAccountRepository _accountRepository;
    protected readonly ICategoryRepository _categoryRepository;
    protected readonly IOperationRepository _operationRepository;
    protected readonly IBankAccountFactory _accountFactory;
    protected readonly ICategoryFactory _categoryFactory;
    protected readonly IOperationFactory _operationFactory;

    public abstract string FormatName { get; }
    public abstract string[] SupportedExtensions { get; }

    protected BaseDataImporter(
        IBankAccountRepository accountRepository,
        ICategoryRepository categoryRepository,
        IOperationRepository operationRepository,
        IBankAccountFactory accountFactory,
        ICategoryFactory categoryFactory,
        IOperationFactory operationFactory)
    {
        _accountRepository = accountRepository;
        _categoryRepository = categoryRepository;
        _operationRepository = operationRepository;
        _accountFactory = accountFactory;
        _categoryFactory = categoryFactory;
        _operationFactory = operationFactory;
    }

    public async Task<ImportResult> ImportAsync(string filePath)
    {
        var result = new ImportResult();

        try
        {
            // Шаблонный метод - общий алгоритм импорта
            await ValidateFile(filePath);
            var fileContent = await ReadFileAsync(filePath);
            var importData = await ParseDataAsync(fileContent);
            await ValidateDataAsync(importData, result);

            if (result.Errors.Count == 0)
            {
                await SaveDataAsync(importData, result);
                result.Success = true;
                result.Message = $"{FormatName} import completed successfully";
            }
            else
            {
                result.Success = false;
                result.Message = $"{FormatName} import completed with errors";
            }
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = $"Error during {FormatName} import: {ex.Message}";
            result.Errors.Add(ex.Message);
        }

        return result;
    }

    // Шаги алгоритма, которые будут переопределены в наследниках
    protected virtual Task ValidateFile(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("File not found", filePath);

        var extension = Path.GetExtension(filePath).ToLower();
        if (!SupportedExtensions.Contains(extension))
            throw new ArgumentException($"Unsupported file extension: {extension}");

        return Task.CompletedTask;
    }

    protected virtual async Task<string> ReadFileAsync(string filePath)
    {
        return await File.ReadAllTextAsync(filePath);
    }

    protected abstract Task<ImportData> ParseDataAsync(string fileContent);

    protected virtual Task ValidateDataAsync(ImportData importData, ImportResult result)
    {
        // Базовая валидация данных
        foreach (var account in importData.BankAccounts)
        {
            if (string.IsNullOrWhiteSpace(account.Name))
                result.Errors.Add($"Account has empty name: {account.Id}");

            if (account.Balance < 0)
                result.Errors.Add($"Account has negative balance: {account.Name}");
        }

        foreach (var category in importData.Categories)
        {
            if (string.IsNullOrWhiteSpace(category.Name))
                result.Errors.Add($"Category has empty name: {category.Id}");
        }

        foreach (var operation in importData.Operations)
        {
            if (operation.Amount <= 0)
                result.Errors.Add($"Operation has invalid amount: {operation.Id}");
        }

        return Task.CompletedTask;
    }

    protected virtual async Task SaveDataAsync(ImportData importData, ImportResult result)
    {
        // Сохранение счетов
        foreach (var account in importData.BankAccounts)
        {
            try
            {
                var existingAccount = _accountRepository.GetById(account.Id);
                if (existingAccount == null)
                {
                    var newAccount = _accountFactory.CreateForImport(
                        account.Id, account.Name, account.Balance, account.CreatedAt);
                    _accountRepository.Add(newAccount);
                    result.AccountsImported++;
                }
            }
            catch (Exception ex)
            {
                result.Errors.Add($"Error importing account {account.Name}: {ex.Message}");
            }
        }

        // Сохранение категорий
        foreach (var category in importData.Categories)
        {
            try
            {
                var existingCategory = _categoryRepository.GetById(category.Id);
                if (existingCategory == null)
                {
                    var newCategory = _categoryFactory.CreateForImport(
                        category.Id, category.Type, category.Name);
                    _categoryRepository.Add(newCategory);
                    result.CategoriesImported++;
                }
            }
            catch (Exception ex)
            {
                result.Errors.Add($"Error importing category {category.Name}: {ex.Message}");
            }
        }

        // Сохранение операций
        foreach (var operation in importData.Operations)
        {
            try
            {
                var existingOperation = _operationRepository.GetById(operation.Id);
                if (existingOperation == null)
                {
                    // Проверяем существование счета и категории
                    var account = _accountRepository.GetById(operation.BankAccountId);
                    var category = _categoryRepository.GetById(operation.CategoryId);

                    if (account != null && category != null)
                    {
                        var newOperation = _operationFactory.CreateForImport(
                            operation.Id, operation.Type, operation.BankAccountId,
                            operation.Amount, operation.CategoryId, operation.Date,
                            operation.Description);

                        _operationRepository.Add(newOperation);
                        result.OperationsImported++;
                    }
                    else
                    {
                        result.Errors.Add($"Operation references non-existent account or category: {operation.Id}");
                    }
                }
            }
            catch (Exception ex)
            {
                result.Errors.Add($"Error importing operation: {ex.Message}");
            }
        }

        await Task.CompletedTask;
    }
}
