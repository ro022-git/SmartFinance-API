using SmartFinance.API.Modules.Finance.Entities;

namespace SmartFinance.API.Modules.Finance.Repositories;

public interface ILoanRepository
{
    Task<Loan?> GetByIdAsync(int id);
    Task<IEnumerable<Loan>> GetAllAsync();
    Task<IEnumerable<Loan>> GetActiveLoansAsync();
    Task<IEnumerable<Loan>> GetOverdueLoansAsync();
    Task<Loan> AddAsync(Loan loan);
    Task<Loan> UpdateAsync(Loan loan);
    Task<bool> DeleteAsync(int id);
    Task<decimal> GetTotalLoanAmountAsync();
    Task<decimal> GetTotalRemainingAmountAsync();
    Task<decimal> GetTotalPaidAmountAsync();
}