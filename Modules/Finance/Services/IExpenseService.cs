using SmartFinance.API.Modules.Finance.DTOs;
using SmartFinance.API.Shared;

namespace SmartFinance.API.Modules.Finance.Services
{
    public interface IExpenseService
    {
        Task<ApiResponse<List<ExpenseResponseDto>>> GetAllAsync();
        Task<ApiResponse<ExpenseResponseDto>> GetByIdAsync(int id);
        Task<ApiResponse<ExpenseResponseDto>> CreateAsync(CreateExpenseDto dto);
        Task<ApiResponse<ExpenseResponseDto>> UpdateAsync(UpdateExpenseDto dto);
        Task<ApiResponse<bool>> DeleteAsync(int id);

        Task<ApiResponse<List<ExpenseResponseDto>>> GetByDateRangeAsync(DateTime start, DateTime end);
        Task<ApiResponse<List<ExpenseResponseDto>>> GetByCategoryAsync(int categoryId);
        Task<ApiResponse<List<ExpenseResponseDto>>> GetByLoanAsync(int loanId);

        Task<ApiResponse<decimal>> GetTotalExpenseAsync(DateTime? start = null, DateTime? end = null);
    }
}
