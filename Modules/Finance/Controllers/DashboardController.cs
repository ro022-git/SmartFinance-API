using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartFinance.API.Modules.Finance.Services;

namespace SmartFinance.API.Modules.Finance.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary([FromQuery] int? year, [FromQuery] int? month)
        {
            var response = await _dashboardService.GetDashboardSummaryAsync(year, month);
            return Ok(response);
        }

        [HttpGet("by-date-range")]
        public async Task<IActionResult> GetByDateRange([FromQuery] DateTime start, [FromQuery] DateTime end)
        {
            var response = await _dashboardService.GetDashboardByDateRangeAsync(start, end);
            return Ok(response);
        }

        [HttpGet("monthly/{year}")]
        public async Task<IActionResult> GetMonthlyBreakdown(int year)
        {
            var response = await _dashboardService.GetMonthlyBreakdownAsync(year);
            return Ok(response);
        }

        [HttpGet("top-categories")]
        public async Task<IActionResult> GetTopCategories([FromQuery] string type, [FromQuery] int count = 5)
        {
            var response = await _dashboardService.GetTopCategoriesAsync(type, count);
            return Ok(response);
        }

        [HttpGet("recent-transactions")]
        public async Task<IActionResult> GetRecentTransactions([FromQuery] int count = 10)
        {
            var response = await _dashboardService.GetRecentTransactionsAsync(count);
            return Ok(response);
        }
    }
}
