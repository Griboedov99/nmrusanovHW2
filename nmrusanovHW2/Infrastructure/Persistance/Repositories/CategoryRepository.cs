using nmrusanovHW2.Domain.Entities;
using nmrusanovHW2.Domain.Enums;
using nmrusanovHW2.Domain.Interfaces.Repositories;

namespace nmrusanovHW2.Infrastructure.Persistence.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly List<Category> _categories = new();

        public Category GetById(Guid id) => _categories.FirstOrDefault(c => c.Id == id);
        public IEnumerable<Category> GetAll() => _categories;

        public IEnumerable<Category> GetByType(OperationType type) =>
            _categories.Where(c => c.Type == type);

        public void Add(Category category)
        {
            _categories.Add(category);
        }

        public void Update(Category category)
        {
            var existing = GetById(category.Id);
            if (existing != null)
            {
                _categories.Remove(existing);
                _categories.Add(category);
            }
        }

        public void Delete(Guid id)
        {
            var category = GetById(id);
            if (category != null)
                _categories.Remove(category);
        }
    }
}