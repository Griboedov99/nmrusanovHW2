using Microsoft.Extensions.DependencyInjection;
using nmrusanovHW2.Application.Commands;
using nmrusanovHW2.Application.Commands.Decorators;
using nmrusanovHW2.Application.Facades;
using nmrusanovHW2.Application.Factories;
using nmrusanovHW2.Application.Services;
using nmrusanovHW2.Domain.Entities;
using nmrusanovHW2.Domain.Enums;
using nmrusanovHW2.Domain.Interfaces;
using nmrusanovHW2.Domain.Interfaces.Repositories;
using nmrusanovHW2.Infrastructure.Diagnostics;
using nmrusanovHW2.Infrastructure.Export;
using nmrusanovHW2.Infrastructure.Import;
using nmrusanovHW2.Infrastructure.Logging;
using nmrusanovHW2.Infrastructure.Persistance.Repositories;
using nmrusanovHW2.Infrastructure.Persistence.Repositories;
using Spectre.Console;

namespace nmrusanovHW2.ConsoleApp;

class Program
{
    private static IServiceProvider _serviceProvider;

    static async Task Main(string[] args)
    {
        // Setup DI container
        _serviceProvider = SetupDependencyInjection();

        // Display banner
        AnsiConsole.Write(new FigletText("HSE Bank").Color(Color.Blue));
        AnsiConsole.MarkupLine("[green]Welcome to HSE Bank Financial Management System[/]");
        AnsiConsole.MarkupLine("[gray]Press any key to continue...[/]");
        Console.ReadKey();

        await RunApplication();
    }

    private static async Task RunApplication()
    {
        while (true)
        {
            Console.Clear();
            AnsiConsole.Write(new FigletText("HSE Bank").Color(Color.Blue));

            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("What would you like to do?")
                    .PageSize(10)
                    .AddChoices(new[] {
                            "Demo Basic Operations",
                            "Demo Analytics",
                            "Demo Commands with Decorators",
                            "Export Data (Visitor Pattern)",
                            "Import Data (Template Method Pattern)",
                            "Exit"
                    }));

            switch (choice)
            {
                case "Demo Basic Operations":
                    await DemoBasicOperations();
                    break;
                case "Demo Analytics":
                    await DemoAnalytics();
                    break;
                case "Demo Commands with Decorators":
                    await DemoCommands();
                    break;
                case "Export Data (Visitor Pattern)":
                    await DemoExport();
                    break;
                case "Import Data (Template Method Pattern)":
                    await DemoImport();
                    break;
                case "Exit":
                    AnsiConsole.MarkupLine("[red]Goodbye![/]");
                    return;
            }
        }
    }

    private static async Task DemoBasicOperations()
    {
        Console.Clear();
        var accountFacade = _serviceProvider.GetService<BankAccountFacade>();
        var categoryFacade = _serviceProvider.GetService<CategoryFacade>();
        var operationFacade = _serviceProvider.GetService<OperationFacade>();

        var panel = new Panel("Demo: Basic Operations") { Border = BoxBorder.Rounded };
        panel.Header = new PanelHeader("HSE Bank Demo", Justify.Center);
        AnsiConsole.Write(panel);

        // Create accounts
        AnsiConsole.MarkupLine("[yellow]Creating bank accounts...[/]");
        var mainAccount = accountFacade.CreateAccount("Main Account", 1000);
        var savingsAccount = accountFacade.CreateAccount("Savings Account", 5000);

        var table = new Table();
        table.AddColumn("Account Name");
        table.AddColumn("Balance");
        table.AddColumn("ID");
        table.AddRow(mainAccount.Name, $"{mainAccount.Balance:C}", mainAccount.Id.ToString()[..8] + "...");
        table.AddRow(savingsAccount.Name, $"{savingsAccount.Balance:C}", savingsAccount.Id.ToString()[..8] + "...");
        AnsiConsole.Write(table);

        // Create categories
        AnsiConsole.MarkupLine("\n[yellow]Creating categories...[/]");
        var salaryCategory = categoryFacade.CreateCategory(OperationType.Income, "Salary");
        var foodCategory = categoryFacade.CreateCategory(OperationType.Expense, "Food");
        var entertainmentCategory = categoryFacade.CreateCategory(OperationType.Expense, "Entertainment");

        // Create operations
        AnsiConsole.MarkupLine("\n[yellow]Creating operations...[/]");
        operationFacade.CreateOperation(OperationType.Income, mainAccount.Id, 2000, salaryCategory.Id, "Monthly salary");
        operationFacade.CreateOperation(OperationType.Expense, mainAccount.Id, 150, foodCategory.Id, "Groceries");
        operationFacade.CreateOperation(OperationType.Expense, mainAccount.Id, 75, entertainmentCategory.Id, "Cinema");

        // Display updated balance
        var updatedAccount = accountFacade.GetAccount(mainAccount.Id);
        AnsiConsole.MarkupLine($"[green]Updated balance for {mainAccount.Name}: {updatedAccount.Balance:C}[/]");

        // Show all data
        AnsiConsole.MarkupLine("\n[yellow]Current Data Summary:[/]");
        DisplayDataSummary(accountFacade.GetAllAccounts(), categoryFacade.GetAllCategories(), operationFacade.GetAllOperations());

        AnsiConsole.MarkupLine("\n[green]Basic operations demo completed successfully![/]");
        AnsiConsole.MarkupLine("[gray]Press any key to continue...[/]");
        Console.ReadKey();
    }

    private static async Task DemoAnalytics()
    {
        Console.Clear();
        var analyticsService = _serviceProvider.GetService<AnalyticsService>();
        var operationFacade = _serviceProvider.GetService<OperationFacade>();

        var panel = new Panel("Demo: Analytics") { Border = BoxBorder.Rounded };
        panel.Header = new PanelHeader("Financial Analytics", Justify.Center);
        AnsiConsole.Write(panel);

        var startDate = DateTime.UtcNow.AddDays(-30);
        var endDate = DateTime.UtcNow;

        // Calculate balance difference
        var balanceDiff = analyticsService.CalculateBalanceDifference(startDate, endDate);

        var balancePanel = new Panel($"{balanceDiff:C}")
        {
            Header = new PanelHeader("Balance Difference (Income - Expenses)"),
            Border = BoxBorder.Rounded
        };
        AnsiConsole.Write(balancePanel);

        // Group by category
        var expensesByCategory = analyticsService.GroupByCategory(startDate, endDate, OperationType.Expense);

        if (expensesByCategory.Any())
        {
            var chart = new BarChart()
                .Width(60)
                .Label("Expenses by Category")
                .CenterLabel();

            foreach (var (categoryId, amount) in expensesByCategory)
            {
                chart.AddItem($"Category {categoryId.ToString()[..8]}", (double)amount, Color.Red);
            }

            AnsiConsole.Write(chart);
        }
        else
        {
            AnsiConsole.MarkupLine("[yellow]No expense data available for the selected period.[/]");
        }

        AnsiConsole.MarkupLine("\n[green]Analytics demo completed successfully![/]");
        AnsiConsole.MarkupLine("[gray]Press any key to continue...[/]");
        Console.ReadKey();
    }

    private static async Task DemoCommands()
    {
        Console.Clear();
        var commandFactory = _serviceProvider.GetService<ICommandFactory>();
        var logger = _serviceProvider.GetService<ILogger>();
        var stopwatch = _serviceProvider.GetService<IStopwatch>();

        var panel = new Panel("Demo: Command Pattern with Decorators") { Border = BoxBorder.Rounded };
        panel.Header = new PanelHeader("Decorator Pattern Demo", Justify.Center);
        AnsiConsole.Write(panel);

        AnsiConsole.MarkupLine("[yellow]Creating account with command pattern...[/]");

        // Create command
        var createAccountCommand = commandFactory.CreateCreateAccountCommand("Investment Account", 10000);

        // Apply decorators
        var timedCommand = new TimingCommandDecorator(createAccountCommand, stopwatch);
        var loggedCommand = new LoggingCommandDecorator(timedCommand, logger);

        await loggedCommand.ExecuteAsync();

        AnsiConsole.MarkupLine("\n[green]Command pattern demo completed successfully![/]");
        AnsiConsole.MarkupLine("[gray]Press any key to continue...[/]");
        Console.ReadKey();
    }

    private static async Task DemoExport()
    {
        Console.Clear();
        try
        {
            var accountFacade = _serviceProvider.GetService<BankAccountFacade>();
            var categoryFacade = _serviceProvider.GetService<CategoryFacade>();
            var operationFacade = _serviceProvider.GetService<OperationFacade>();
            var exporterFactory = _serviceProvider.GetService<ExporterFactory>();

            var panel = new Panel("Demo: Data Export (Visitor Pattern)") { Border = BoxBorder.Rounded };
            panel.Header = new PanelHeader("Multiple Format Export", Justify.Center);
            AnsiConsole.Write(panel);

            // Get data
            var accounts = accountFacade.GetAllAccounts();
            var categories = categoryFacade.GetAllCategories();
            var operations = operationFacade.GetAllOperations();

            // Check if there is data to export
            if (!accounts.Any() && !categories.Any() && !operations.Any())
            {
                AnsiConsole.MarkupLine("[red]No data available for export![/]");
                AnsiConsole.MarkupLine("[yellow]Please run 'Demo Basic Operations' first to create some data.[/]");
                AnsiConsole.MarkupLine("[gray]Press any key to continue...[/]");
                Console.ReadKey();
                return;
            }

            DisplayDataSummary(accounts, categories, operations);

            // Select export format
            var formatChoice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select export format:")
                    .PageSize(6)
                    .AddChoices(new[] {
                            "CSV",
                            "JSON",
                            "YAML",
                            "Text",
                            "All Formats"
                    }));

            var exporters = formatChoice == "All Formats"
                ? exporterFactory.GetAllExporters()
                : new[] { exporterFactory.CreateExporter(ParseFormat(formatChoice)) };

            foreach (var exporter in exporters)
            {
                await PerformExport(exporter, accounts, categories, operations);
            }

            AnsiConsole.MarkupLine("\n[green]Data export demo completed successfully![/]");
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Error in export: {ex.Message}[/]");
        }

        AnsiConsole.MarkupLine("[gray]Press any key to continue...[/]");
        Console.ReadKey();
    }

    private static async Task DemoImport()
    {
        Console.Clear();
        try
        {
            var importerFactory = _serviceProvider.GetService<ImporterFactory>();
            var accountFacade = _serviceProvider.GetService<BankAccountFacade>();
            var categoryFacade = _serviceProvider.GetService<CategoryFacade>();
            var operationFacade = _serviceProvider.GetService<OperationFacade>();

            var panel = new Panel("Demo: Data Import (Template Method Pattern)") { Border = BoxBorder.Rounded };
            panel.Header = new PanelHeader("Multiple Format Import", Justify.Center);
            AnsiConsole.Write(panel);

            // Show current data
            var currentAccounts = accountFacade.GetAllAccounts();
            var currentCategories = categoryFacade.GetAllCategories();
            var currentOperations = operationFacade.GetAllOperations();

            AnsiConsole.MarkupLine("[yellow]Current data before import:[/]");
            DisplayDataSummary(currentAccounts, currentCategories, currentOperations);

            // Show supported formats
            var availableImporters = importerFactory.GetAllImporters(); // Переименовали переменную
            AnsiConsole.MarkupLine("\n[yellow]Supported import formats:[/]");
            foreach (var importerItem in availableImporters) // Переименовали переменную
            {
                AnsiConsole.MarkupLine($"[gray]{importerItem.FormatName}: {string.Join(", ", importerItem.SupportedExtensions)}[/]");
            }

            // Ask for file path
            AnsiConsole.WriteLine();
            var filePath = AnsiConsole.Ask<string>("Enter the path to the file for import:");

            if (!File.Exists(filePath))
            {
                AnsiConsole.MarkupLine("[red]File not found![/]");
                AnsiConsole.MarkupLine("[gray]Press any key to continue...[/]");
                Console.ReadKey();
                return;
            }

            // Create appropriate importer
            var dataImporter = importerFactory.CreateImporter(filePath); // Переименовали переменную
            AnsiConsole.MarkupLine($"[blue]Using {dataImporter.FormatName} importer...[/]");

            // Perform import
            var result = await dataImporter.ImportAsync(filePath); // Используем переименованную переменную

            // Show results
            DisplayImportResult(result);

            // Show updated data
            AnsiConsole.MarkupLine("\n[yellow]Data after import:[/]");
            var updatedAccounts = accountFacade.GetAllAccounts();
            var updatedCategories = categoryFacade.GetAllCategories();
            var updatedOperations = operationFacade.GetAllOperations();
            DisplayDataSummary(updatedAccounts, updatedCategories, updatedOperations);

        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Error during import: {ex.Message}[/]");
        }

        AnsiConsole.MarkupLine("[gray]Press any key to continue...[/]");
        Console.ReadKey();
    }

    private static async Task PerformExport(IDataExporter exporter, IEnumerable<BankAccount> accounts,
        IEnumerable<Category> categories, IEnumerable<Operation> operations)
    {
        try
        {
            AnsiConsole.MarkupLine($"\n[blue]Processing {exporter.FormatName} export...[/]");

            // Use Visitor pattern - exporter visits all entities
            var exportData = exporter.Export(accounts, categories, operations);

            var fileName = $"export_{DateTime.Now:yyyyMMdd_HHmmss}{exporter.FileExtension}";

            // Show preview
            AnsiConsole.MarkupLine($"[yellow]Preview (first 3 lines):[/]");
            var previewLines = exportData.Split('\n').Take(3);
            foreach (var line in previewLines)
            {
                AnsiConsole.WriteLine(line);
            }

            if (exportData.Split('\n').Length > 3)
            {
                AnsiConsole.MarkupLine("[gray]... (truncated)[/]");
            }

            // Save to file
            await File.WriteAllTextAsync(fileName, exportData);
            AnsiConsole.MarkupLine($"[green]{exporter.FormatName} data saved to: {fileName}[/]");

            // Show statistics
            var statsTable = new Table();
            statsTable.Border = TableBorder.Rounded;
            statsTable.Title = new TableTitle($"{exporter.FormatName} Export Statistics");
            statsTable.AddColumn("Metric");
            statsTable.AddColumn("Value");

            statsTable.AddRow("Accounts", accounts.Count().ToString());
            statsTable.AddRow("Categories", categories.Count().ToString());
            statsTable.AddRow("Operations", operations.Count().ToString());
            statsTable.AddRow("File Size", $"{exportData.Length} bytes");
            statsTable.AddRow("File Path", Path.GetFullPath(fileName));

            AnsiConsole.Write(statsTable);

        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Error exporting to {exporter.FormatName}: {ex.Message}[/]");
        }
    }

    private static void DisplayDataSummary(IEnumerable<BankAccount> accounts, IEnumerable<Category> categories, IEnumerable<Operation> operations)
    {
        var summaryTable = new Table();
        summaryTable.Border = TableBorder.Rounded;
        summaryTable.Title = new TableTitle("Data Summary");
        summaryTable.AddColumn("Data Type");
        summaryTable.AddColumn("Count");
        summaryTable.AddColumn("Details");

        summaryTable.AddRow("Bank Accounts", accounts.Count().ToString(),
            $"Total Balance: {accounts.Sum(a => a.Balance):C}");
        summaryTable.AddRow("Categories", categories.Count().ToString(),
            $"Income: {categories.Count(c => c.Type == OperationType.Income)}, Expense: {categories.Count(c => c.Type == OperationType.Expense)}");
        summaryTable.AddRow("Operations", operations.Count().ToString(),
            $"Income: {operations.Count(o => o.Type == OperationType.Income)}, Expense: {operations.Count(o => o.Type == OperationType.Expense)}");

        AnsiConsole.Write(summaryTable);
    }

    private static void DisplayImportResult(ImportResult result)
    {
        var resultColor = result.Success ? "green" : "red";
        var resultPanel = new Panel(result.Message)
        {
            Border = BoxBorder.Rounded,
            Header = new PanelHeader(result.Success ? "Import Successful" : "Import Failed")
        };

        AnsiConsole.Write(resultPanel);

        // Import statistics
        var statsTable = new Table();
        statsTable.Border = TableBorder.Rounded;
        statsTable.Title = new TableTitle("Import Statistics");
        statsTable.AddColumn("Data Type");
        statsTable.AddColumn("Imported");

        statsTable.AddRow("Bank Accounts", result.AccountsImported.ToString());
        statsTable.AddRow("Categories", result.CategoriesImported.ToString());
        statsTable.AddRow("Operations", result.OperationsImported.ToString());

        AnsiConsole.Write(statsTable);

        // Show errors if any
        if (result.Errors.Any())
        {
            AnsiConsole.MarkupLine("[red]Errors during import:[/]");
            foreach (var error in result.Errors.Take(5)) // Limit output
            {
                AnsiConsole.MarkupLine($"[gray]{error}[/]");
            }

            if (result.Errors.Count > 5)
            {
                AnsiConsole.MarkupLine($"[gray]... and {result.Errors.Count - 5} more errors[/]");
            }
        }
    }

    private static ExportFormat ParseFormat(string format)
    {
        return format.ToUpper() switch
        {
            "CSV" => ExportFormat.Csv,
            "JSON" => ExportFormat.Json,
            "YAML" => ExportFormat.Yaml,
            "TEXT" => ExportFormat.Text,
            _ => throw new ArgumentException($"Unknown format: {format}")
        };
    }

    private static ServiceProvider SetupDependencyInjection()
    {
        return new ServiceCollection()
            // Factories
            .AddTransient<IBankAccountFactory, BankAccountFactory>()
            .AddTransient<ICategoryFactory, CategoryFactory>()
            .AddTransient<IOperationFactory, OperationFactory>()

            // Repositories
            .AddSingleton<IBankAccountRepository, BankAccountRepository>()
            .AddSingleton<ICategoryRepository, CategoryRepository>()
            .AddSingleton<IOperationRepository, OperationRepository>()

            // Facades
            .AddTransient<BankAccountFacade>()
            .AddTransient<CategoryFacade>()
            .AddTransient<OperationFacade>()

            // Services
            .AddTransient<AnalyticsService>()
            .AddTransient<BalanceRecalculationService>()

            // Commands
            .AddTransient<ICommandFactory, CommandFactory>()

            // Infrastructure
            .AddTransient<ILogger, ConsoleLogger>()
            .AddTransient<IStopwatch, StopwatchAdapter>()

            // Exporters
            .AddTransient<ExporterFactory>()
            .AddTransient<CsvExporter>()
            .AddTransient<JsonExporter>()
            .AddTransient<YamlExporter>()
            .AddTransient<ExportVisitor>()

            // Importers
            .AddTransient<ImporterFactory>()
            .AddTransient<CsvImporter>()
            .AddTransient<JsonImporter>()
            .AddTransient<YamlImporter>()

            .BuildServiceProvider();
    }
}
