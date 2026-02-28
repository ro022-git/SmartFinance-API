using SmartFinance.API.Modules.Finance.DTOs;
using SmartFinance.API.Shared;

namespace SmartFinance.API.Modules.Finance.Services;

public interface IIncomeService
{
    Task<ApiResponse<List<IncomeResponseDto>>> GetAllAsync();
    Task<ApiResponse<IncomeResponseDto>> GetByIdAsync(int id);
    Task<ApiResponse<List<IncomeResponseDto>>> GetByDateRangeAsync(DateTime start, DateTime end);
    Task<ApiResponse<List<IncomeResponseDto>>> GetByCategoryAsync(int categoryId);
    Task<ApiResponse<IncomeResponseDto>> CreateAsync(CreateIncomeDto dto);
    Task<ApiResponse<IncomeResponseDto>> UpdateAsync(UpdateIncomeDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
    Task<ApiResponse<decimal>> GetTotalIncomeAsync(DateTime? start = null, DateTime? end = null);
}
