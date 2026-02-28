using SmartFinance.API.Modules.Finance.Entities;

namespace SmartFinance.API.Modules.Finance.Repositories;

public interface IIncomeRepository
{
    Task<Income?> GetByIdAsync(int id);
    Task<IEnumerable<Income>> GetAllAsync();
    Task<IEnumerable<Income>> GetByDateRangeAsync(DateTime start, DateTime end);
    Task<IEnumerable<Income>> GetByCategoryAsync(int categoryId);
    Task<Income> AddAsync(Income income);
    Task<Income> UpdateAsync(Income income);
    Task<bool> DeleteAsync(int id);
    Task<decimal> GetTotalIncomeAsync(DateTime? start = null, DateTime? end = null);
}
