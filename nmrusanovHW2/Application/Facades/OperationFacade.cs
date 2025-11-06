using nmrusanovHW2.Application.Factories;
using nmrusanovHW2.Domain.Entities;
using nmrusanovHW2.Domain.Enums;
using nmrusanovHW2.Domain.Interfaces.Repositories;

namespace nmrusanovHW2.Application.Facades;

public class OperationFacade
{
    private readonly IOperationRepository _repository;
    private readonly IOperationFactory _factory;
    private readonly IBankAccountRepository _accountRepository;

    public OperationFacade(IOperationRepository repository, IOperationFactory factory, IBankAccountRepository accountRepository)
    {
        _repository = repository;
        _factory = factory;
        _accountRepository = accountRepository;
    }

    public Operation CreateOperation(OperationType type, Guid bankAccountId, decimal amount, Guid categoryId, string description = null)
    {
        var operation = _factory.Create(type, bankAccountId, amount, categoryId, description);

        // Update account balance
        var account = _accountRepository.GetById(bankAccountId);
        if (account != null)
        {
            var newBalance = type == OperationType.Income
                ? account.Balance + amount
                : account.Balance - amount;
            account.UpdateBalance(newBalance);
            _accountRepository.Update(account);
        }

        _repository.Add(operation);
        return operation;
    }

    public void UpdateOperationDescription(Guid operationId, string newDescription)
    {
        var operation = _repository.GetById(operationId);
        operation.UpdateDescription(newDescription);
        _repository.Update(operation);
    }

    public void DeleteOperation(Guid operationId)
    {
        var operation = _repository.GetById(operationId);
        if (operation != null)
        {
            // Revert account balance
            var account = _accountRepository.GetById(operation.BankAccountId);
            if (account != null)
            {
                var newBalance = operation.Type == OperationType.Income
                    ? account.Balance - operation.Amount
                    : account.Balance + operation.Amount;
                account.UpdateBalance(newBalance);
                _accountRepository.Update(account);
            }

            _repository.Delete(operationId);
        }
    }

    public Operation GetOperation(Guid operationId) => _repository.GetById(operationId);
    public IEnumerable<Operation> GetAllOperations() => _repository.GetAll();
    public IEnumerable<Operation> GetOperationsByAccount(Guid accountId) => _repository.GetByAccountId(accountId);
    public IEnumerable<Operation> GetOperationsByDateRange(DateTime startDate, DateTime endDate) => _repository.GetByDateRange(startDate, endDate);
}
