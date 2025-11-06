using nmrusanovHW2.Domain.Entities;
using nmrusanovHW2.Domain.Enums;
using nmrusanovHW2.Domain.Interfaces.Repositories;

namespace nmrusanovHW2.Application.Services;
public class BalanceRecalculationService
{
    private readonly IBankAccountRepository _accountRepository;
    private readonly IOperationRepository _operationRepository;

    public BalanceRecalculationService(IBankAccountRepository accountRepository, IOperationRepository operationRepository)
    {
        _accountRepository = accountRepository;
        _operationRepository = operationRepository;
    }

    public void RecalculateAllBalances()
    {
        var accounts = _accountRepository.GetAll();

        foreach (var account in accounts)
        {
            var operations = _operationRepository.GetByAccountId(account.Id);
            var newBalance = CalculateAccountBalance(operations);
            account.UpdateBalance(newBalance);
            _accountRepository.Update(account);
        }
    }

    private decimal CalculateAccountBalance(IEnumerable<Operation> operations)
    {
        decimal balance = 0;

        foreach (var operation in operations)
        {
            balance += operation.Type == OperationType.Income ? operation.Amount : -operation.Amount;
        }

        return balance;
    }
}
