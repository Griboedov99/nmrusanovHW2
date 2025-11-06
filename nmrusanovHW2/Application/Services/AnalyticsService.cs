using nmrusanovHW2.Domain.Enums;
using nmrusanovHW2.Domain.Interfaces.Repositories;

namespace nmrusanovHW2.Application.Services;

public class AnalyticsService
{
    private readonly IOperationRepository _operationRepository;

    public AnalyticsService(IOperationRepository operationRepository)
    {
        _operationRepository = operationRepository;
    }

    public decimal CalculateBalanceDifference(DateTime startDate, DateTime endDate)
    {
        var operations = _operationRepository.GetByDateRange(startDate, endDate);

        var income = operations.Where(o => o.Type == OperationType.Income).Sum(o => o.Amount);
        var expense = operations.Where(o => o.Type == OperationType.Expense).Sum(o => o.Amount);

        return income - expense;
    }

    public Dictionary<Guid, decimal> GroupByCategory(DateTime startDate, DateTime endDate, OperationType operationType)
    {
        return _operationRepository
            .GetByDateRange(startDate, endDate)
            .Where(o => o.Type == operationType)
            .GroupBy(o => o.CategoryId)
            .ToDictionary(g => g.Key, g => g.Sum(o => o.Amount));
    }
}
