using nmrusanovHW2.Application.Factories;
using nmrusanovHW2.Domain.Entities;
using nmrusanovHW2.Domain.Enums;
using nmrusanovHW2.Domain.Interfaces.Repositories;

namespace nmrusanovHW2.Application.Facades;

public class CategoryFacade
{
    private readonly ICategoryRepository _repository;
    private readonly ICategoryFactory _factory;

    public CategoryFacade(ICategoryRepository repository, ICategoryFactory factory)
    {
        _repository = repository;
        _factory = factory;
    }

    public Category CreateCategory(OperationType type, string name)
    {
        var category = _factory.Create(type, name);
        _repository.Add(category);
        return category;
    }

    public void UpdateCategoryName(Guid categoryId, string newName)
    {
        var category = _repository.GetById(categoryId);
        category.UpdateName(newName);
        _repository.Update(category);
    }

    public void DeleteCategory(Guid categoryId)
    {
        _repository.Delete(categoryId);
    }

    public Category GetCategory(Guid categoryId) => _repository.GetById(categoryId);
    public IEnumerable<Category> GetAllCategories() => _repository.GetAll();
    public IEnumerable<Category> GetCategoriesByType(OperationType type) => _repository.GetByType(type);
}
