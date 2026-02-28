using SmartFinance.API.Modules.Finance.DTOs;
using SmartFinance.API.Shared;

namespace SmartFinance.API.Modules.Finance.Services;

public interface ILoanService
{
    Task<ApiResponse<List<LoanResponseDto>>> GetAllAsync();
    Task<ApiResponse<LoanResponseDto>> GetByIdAsync(int id);
    Task<ApiResponse<LoanResponseDto>> CreateAsync(CreateLoanDto dto);
    Task<ApiResponse<LoanResponseDto>> UpdateAsync(UpdateLoanDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);

    Task<ApiResponse<List<LoanResponseDto>>> GetActiveLoansAsync();
    Task<ApiResponse<List<LoanResponseDto>>> GetOverdueLoansAsync();
    Task<ApiResponse<LoanSummaryDto>> GetLoanSummaryAsync();

    Task<ApiResponse<List<ExpenseResponseDto>>> GetLoanPaymentsAsync(int loanId);
}
