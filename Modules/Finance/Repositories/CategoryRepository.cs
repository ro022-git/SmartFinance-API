using Microsoft.EntityFrameworkCore;
using SmartFinance.API.Infrastructure.Data;
using SmartFinance.API.Modules.Finance.Entities;

namespace SmartFinance.API.Modules.Finance.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _appDbContext;
    public CategoryRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        return await _appDbContext.Categories
            .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        return await _appDbContext.Categories
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<Category> AddAsync(Category category)
    {
        category.CreatedAt = DateTime.UtcNow;
        category.IsActive = true;
        category.UpdatedAt = null;

        await _appDbContext.Categories.AddAsync(category);
        await _appDbContext.SaveChangesAsync();

        return category;
    }

    public async Task<Category> UpdateAsync(Category category)
    {
        category.UpdatedAt = DateTime.UtcNow;

        _appDbContext.Categories.Update(category);
        await _appDbContext.SaveChangesAsync();

        return category;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await GetByIdAsync(id);
        if (category == null)
            return false;

        category.IsActive = false;
        category.UpdatedAt = DateTime.UtcNow;

        await _appDbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsByNameAsync(string name, string type)
    {
        return await _appDbContext.Categories
            .AnyAsync(c => c.Name.ToLower() == name.ToLower()
                && c.Type == type
                && c.IsActive);
    }

    public async Task<IEnumerable<Category>> GetByTypeAsync(string type)
    {
        return await _appDbContext.Categories
            .Where(c => c.Type == type && c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }
}
