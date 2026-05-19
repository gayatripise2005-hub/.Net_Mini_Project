using CategoryProductCrud7.Entity.Model;

namespace CategoryProductCrud7.Service.Definition
{
    public interface ICategoryService
    {
        Task<List<Category>> GetAllAsync
            (int page = 1, int pageSize = 10);

        Task<Category> GetById(int id);

        Task<Category> Add(Category category);

        Task<Category> Update(Category category);

        Task<bool> Delete(Category category);
    }
}
