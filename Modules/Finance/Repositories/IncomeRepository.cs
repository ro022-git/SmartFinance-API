using Microsoft.EntityFrameworkCore;
using SmartFinance.API.Infrastructure.Data;
using SmartFinance.API.Modules.Finance.Entities;

namespace SmartFinance.API.Modules.Finance.Repositories;

public class IncomeRepository : IIncomeRepository
{
    private readonly AppDbContext _appDbContext;
    public IncomeRepository(AppDbContext context)
    {
        _appDbContext = context;
    }

    public async Task<Income?> GetByIdAsync(int id)
    {
        return await _appDbContext.Incomes
            .Include(i => i.Category)
            .FirstOrDefaultAsync(i => i.Id == id && i.IsActive);
    }

    public async Task<IEnumerable<Income>> GetAllAsync()
    {
        return await _appDbContext.Incomes
            .Include(i => i.Category)
            .Where(i => i.IsActive)
            .OrderByDescending(i => i.Date)
            .ToListAsync();
    }

    public async Task<IEnumerable<Income>> GetByDateRangeAsync(DateTime start, DateTime end)
    {
        return await _appDbContext.Incomes
            .Include(i => i.Category)
            .Where(i => i.IsActive && i.Date >= start && i.Date <= end)
            .OrderByDescending(i => i.Date)
            .ToListAsync();
    }

    public async Task<IEnumerable<Income>> GetByCategoryAsync(int categoryId)
    {
        return await _appDbContext.Incomes
            .Include(i => i.Category)
            .Where(i => i.IsActive && i.CategoryId == categoryId)
            .OrderByDescending(i => i.Date)
            .ToListAsync();
    }

    public async Task<Income> AddAsync(Income income)
    {
        income.CreatedAt = DateTime.UtcNow;
        income.IsActive = true;

        await _appDbContext.Incomes.AddAsync(income);
        await _appDbContext.SaveChangesAsync();

        return income;
    }

    public async Task<Income> UpdateAsync(Income income)
    {
        income.UpdatedAt = DateTime.UtcNow;
        _appDbContext.Incomes.Update(income);
        await _appDbContext.SaveChangesAsync();

        return income;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var income = await GetByIdAsync(id);
        if (income == null)
            return false;

        income.IsActive = false;
        income.UpdatedAt = DateTime.UtcNow;
        await _appDbContext.SaveChangesAsync();

        return true;
    }

    public async Task<decimal> GetTotalIncomeAsync(DateTime? start = null, DateTime? end = null)
    {
        var query = _appDbContext.Incomes.Where(i => i.IsActive);

        if (start.HasValue)
            query = query.Where(i => i.Date >= start.Value);
        if (end.HasValue)
            query = query.Where(i => i.Date <= end.Value);

        return await query.SumAsync(i => i.Amount);
    }
}
