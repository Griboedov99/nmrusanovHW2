using nmrusanovHW2.Domain.Entities;

namespace nmrusanovHW2.Infrastructure.Import.Models;

public class ImportData
{
    public List<BankAccount> BankAccounts { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public List<Operation> Operations { get; set; } = new();
    public DateTime ImportDate { get; set; }
}
