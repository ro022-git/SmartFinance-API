using SmartFinance.API.Modules.Finance.DTOs;
using SmartFinance.API.Shared;

namespace SmartFinance.API.Modules.Finance.Services;

public interface IDashboardService
{
    Task<ApiResponse<DashboardSummaryDto>> GetDashboardSummaryAsync(int? year = null, int? month = null);
    Task<ApiResponse<DashboardSummaryDto>> GetDashboardByDateRangeAsync(DateTime start, DateTime end);
    Task<ApiResponse<List<MonthlySummaryDto>>> GetMonthlyBreakdownAsync(int year);
    Task<ApiResponse<List<CategoryBreakdownDto>>> GetTopCategoriesAsync(string type, int count = 5);
    Task<ApiResponse<List<RecentTransactionDto>>> GetRecentTransactionsAsync(int count = 10);
}
