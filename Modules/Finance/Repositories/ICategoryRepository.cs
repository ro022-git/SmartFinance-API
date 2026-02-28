using SmartFinance.API.Modules.Finance.Entities;

namespace SmartFinance.API.Modules.Finance.Repositories
{
    public interface ICategoryRepository
    {
        Task<Category?> GetByIdAsync(int id);
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category> AddAsync(Category category);
        Task<Category> UpdateAsync(Category category);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsByNameAsync(string name, string type);
        Task<IEnumerable<Category>> GetByTypeAsync(string type);
    }
}
