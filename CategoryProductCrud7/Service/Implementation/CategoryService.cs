using CategoryProductCrud7.Entity.Model;
using CategoryProductCrud7.Repository.Definition;
using CategoryProductCrud7.Service.Definition;

namespace CategoryProductCrud7.Service.Implementation
{
    public class CategoryService : ICategoryService
    {
        private readonly IRepository<Category> _repository;

        public CategoryService(IRepository<Category> repository)
        {
            _repository = repository;
        }
        public async Task<List<Category>> GetAllAsync
            (int page = 1, int pageSize = 10)
        {
            return await _repository
                .GetAllAsync(page, pageSize);
        }
        public async Task<Category> GetById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid category ID.");
            return await _repository.GetById(id);
        }
        public async Task<Category> Add(Category category)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category));
            return await _repository.Add(category);
        }
        public async Task<Category> Update(Category category)
        {
            if (category == null || category.Id <= 0)
                throw new ArgumentException("Invalid category.");
            return await _repository.Update(category);
        }
        public async Task<bool> Delete(Category category)
        {
            return await _repository.Delete(category);
        }
    }
}
