using nmrusanovHW2.Application.Facades;
using nmrusanovHW2.Domain.Enums;

namespace nmrusanovHW2.Application.Commands;

public class CreateCategoryCommand : ICommand
{
    private readonly CategoryFacade _facade;
    private readonly OperationType _type;
    private readonly string _name;

    public CreateCategoryCommand(CategoryFacade facade, OperationType type, string name)
    {
        _facade = facade;
        _type = type;
        _name = name;
    }

    public async Task ExecuteAsync()
    {
        await Task.Run(() => _facade.CreateCategory(_type, _name));
    }
}
