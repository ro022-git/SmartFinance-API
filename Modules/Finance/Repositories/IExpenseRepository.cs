using SmartFinance.API.Modules.Finance.Entities;

namespace SmartFinance.API.Modules.Finance.Repositories
{
    public interface IExpenseRepository
    {
        Task<Expense?> GetByIdAsync(int id);
        Task<IEnumerable<Expense>> GetAllAsync();
        Task<IEnumerable<Expense>> GetByDateRangeAsync(DateTime start, DateTime end);
        Task<IEnumerable<Expense>> GetByCategoryAsync(int categoryId);
        Task<IEnumerable<Expense>> GetByLoanAsync(int loanId);
        Task<Expense> AddAsync(Expense expense);
        Task<Expense> UpdateAsync(Expense expense);
        Task<bool> DeleteAsync(int id);
        Task<decimal> GetTotalExpenseAsync(DateTime? start = null, DateTime? end = null);
    }
}
