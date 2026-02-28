using Microsoft.EntityFrameworkCore;
using SmartFinance.API.Infrastructure.Data;
using SmartFinance.API.Modules.Finance.DTOs;
using SmartFinance.API.Shared;

namespace SmartFinance.API.Modules.Finance.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly AppDbContext _context;

        public DashboardService(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }

        public async Task<ApiResponse<DashboardSummaryDto>> GetDashboardSummaryAsync(int? year = null, int? month = null)
        {
            var incomesQuery = _context.Incomes.Where(i => i.IsActive);
            var expensesQuery = _context.Expenses.Where(e => e.IsActive);
            var loansQuery = _context.Loans.Where(l => l.IsActive);

            if (year.HasValue)
            {
                incomesQuery = incomesQuery.Where(i => i.Date.Year == year.Value);
                expensesQuery = expensesQuery.Where(e => e.Date.Year == year.Value);

                if (month.HasValue)
                {
                    incomesQuery = incomesQuery.Where(i => i.Date.Month == month.Value);
                    expensesQuery = expensesQuery.Where(e => e.Date.Month == month.Value);
                }
            }

            var incomes = await incomesQuery.ToListAsync();
            var expenses = await expensesQuery.ToListAsync();
            var loans = await loansQuery.ToListAsync();

            var totalIncome = incomes.Sum(i => i.Amount);
            var totalExpense = expenses.Sum(e => e.Amount);
            var totalLoanAmount = loans.Sum(l => l.TotalAmount);
            var remainingLoanAmount = loans.Sum(l => l.RemainingAmount);

            var topIncomeCategories = await _context.Incomes
                .Where(i => i.IsActive)
                .Include(i => i.Category)
                .GroupBy(i => new { i.CategoryId, i.Category.Name })
                .Select(g => new CategoryBreakdownDto
                {
                    CategoryId = g.Key.CategoryId,
                    CategoryName = g.Key.Name,
                    Total = g.Sum(i => i.Amount),
                    Count = g.Count(),
                    Percentage = totalIncome > 0 ? (g.Sum(i => i.Amount) / totalIncome) * 100 : 0
                })
                .OrderByDescending(c => c.Total)
                .Take(5)
                .ToListAsync();

            var topExpenseCategories = await _context.Expenses
                .Where(e => e.IsActive)
                .Include(e => e.Category)
                .GroupBy(e => new { e.CategoryId, e.Category.Name })
                .Select(g => new CategoryBreakdownDto
                {
                    CategoryId = g.Key.CategoryId,
                    CategoryName = g.Key.Name,
                    Total = g.Sum(e => e.Amount),
                    Count = g.Count(),
                    Percentage = totalExpense > 0 ? (g.Sum(e => e.Amount) / totalExpense) * 100 : 0
                })
                .OrderByDescending(c => c.Total)
                .Take(5)
                .ToListAsync();

            var monthlyBreakdown = expenses
                .GroupBy(e => new { e.Date.Year, e.Date.Month })
                .Select(g => new MonthlySummaryDto
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Expense = g.Sum(e => e.Amount),
                    Income = incomes.Where(i => i.Date.Year == g.Key.Year
                                             && i.Date.Month == g.Key.Month)
                                   .Sum(i => i.Amount),
                    TransactionCount = g.Count() +
                        incomes.Count(i => i.Date.Year == g.Key.Year
                                        && i.Date.Month == g.Key.Month)
                })
                .OrderByDescending(m => m.Year)
                .ThenByDescending(m => m.Month)
                .Take(12)
                .ToList();

            var recentIncomes = incomes
                .Where(i => i.IsActive)
                .Select(i => new RecentTransactionDto
                {
                    Id = i.Id,
                    Type = "Income",
                    Amount = i.Amount,
                    Description = i.Source,
                    CategoryName = i.Category != null ? i.Category.Name : "Unknown",
                    Date = i.Date
                });

            var recentExpenses = expenses
                .Where(e => e.IsActive)
                .Select(e => new RecentTransactionDto
                {
                    Id = e.Id,
                    Type = "Expense",
                    Amount = e.Amount,
                    Description = e.Description,
                    CategoryName = e.Category != null ? e.Category.Name : "Unknown",
                    Date = e.Date
                });

            var recentTransactions = recentIncomes
                .Union(recentExpenses)
                .OrderByDescending(t => t.Date)
                .Take(10)
                .ToList();

            var summary = new DashboardSummaryDto
            {
                TotalIncome = totalIncome,
                TotalExpense = totalExpense,
                TotalLoanAmount = totalLoanAmount,
                RemainingLoanAmount = remainingLoanAmount,
                IncomeCount = incomes.Count,
                ExpenseCount = expenses.Count,
                ActiveLoanCount = loans.Count(l => l.RemainingAmount > 0),
                OverdueLoanCount = loans.Count(l => l.RemainingAmount > 0 && l.DueDate < DateTime.UtcNow),
                MonthlyBreakdown = monthlyBreakdown,
                TopIncomeCategories = topIncomeCategories,
                TopExpenseCategories = topExpenseCategories,
                RecentTransactions = recentTransactions
            };

            return ApiResponse<DashboardSummaryDto>.SuccessResponse(summary, "Dashboard summary retrieved successfully");
        }

        public async Task<ApiResponse<DashboardSummaryDto>> GetDashboardByDateRangeAsync(DateTime start, DateTime end)
        {
            var incomes = await _context.Incomes
                .Include(i => i.Category)
                .Where(i => i.IsActive && i.Date >= start && i.Date <= end)
                .ToListAsync();

            var expenses = await _context.Expenses
                .Include(e => e.Category)
                .Where(e => e.IsActive && e.Date >= start && e.Date <= end)
                .ToListAsync();

            var loans = await _context.Loans
                .Where(l => l.IsActive)
                .ToListAsync();

            var totalIncome = incomes.Sum(i => i.Amount);
            var totalExpense = expenses.Sum(e => e.Amount);

            var topIncomeCategories = incomes
                .GroupBy(i => new { i.CategoryId, i.Category.Name })
                .Select(g => new CategoryBreakdownDto
                {
                    CategoryId = g.Key.CategoryId,
                    CategoryName = g.Key.Name,
                    Total = g.Sum(i => i.Amount),
                    Count = g.Count(),
                    Percentage = totalIncome > 0 ? (g.Sum(i => i.Amount) / totalIncome) * 100 : 0
                })
                .OrderByDescending(c => c.Total)
                .Take(5)
                .ToList();

            var topExpenseCategories = expenses
                .GroupBy(e => new { e.CategoryId, e.Category.Name })
                .Select(g => new CategoryBreakdownDto
                {
                    CategoryId = g.Key.CategoryId,
                    CategoryName = g.Key.Name,
                    Total = g.Sum(e => e.Amount),
                    Count = g.Count(),
                    Percentage = totalExpense > 0 ? (g.Sum(e => e.Amount) / totalExpense) * 100 : 0
                })
                .OrderByDescending(c => c.Total)
                .Take(5)
                .ToList();

            var summary = new DashboardSummaryDto
            {
                TotalIncome = totalIncome,
                TotalExpense = totalExpense,
                TotalLoanAmount = loans.Sum(l => l.TotalAmount),
                RemainingLoanAmount = loans.Sum(l => l.RemainingAmount),
                IncomeCount = incomes.Count,
                ExpenseCount = expenses.Count,
                TopIncomeCategories = topIncomeCategories,
                TopExpenseCategories = topExpenseCategories,
                RecentTransactions = incomes.Select(i => new RecentTransactionDto
                {
                    Id = i.Id,
                    Type = "Income",
                    Amount = i.Amount,
                    Description = i.Source,
                    CategoryName = i.Category?.Name,
                    Date = i.Date
                })
                .Union(expenses.Select(e => new RecentTransactionDto
                {
                    Id = e.Id,
                    Type = "Expense",
                    Amount = e.Amount,
                    Description = e.Description,
                    CategoryName = e.Category?.Name,
                    Date = e.Date
                }))
                .OrderByDescending(t => t.Date)
                .Take(10)
                .ToList()
            };

            return ApiResponse<DashboardSummaryDto>.SuccessResponse(summary, "Dashboard summary retrieved successfully");
        }

        public async Task<ApiResponse<List<MonthlySummaryDto>>> GetMonthlyBreakdownAsync(int year)
        {
            var monthlyData = await _context.Expenses
                .Where(e => e.IsActive && e.Date.Year == year)
                .GroupBy(e => e.Date.Month)
                .Select(g => new MonthlySummaryDto
                {
                    Year = year,
                    Month = g.Key,
                    Expense = g.Sum(e => e.Amount),
                    Income = _context.Incomes
                        .Where(i => i.IsActive && i.Date.Year == year && i.Date.Month == g.Key)
                        .Sum(i => i.Amount),
                    TransactionCount = g.Count() + _context.Incomes
                        .Count(i => i.IsActive && i.Date.Year == year && i.Date.Month == g.Key)
                })
                .OrderBy(m => m.Month)
                .ToListAsync();

            return ApiResponse<List<MonthlySummaryDto>>.SuccessResponse(monthlyData, "Monthly breakdown retrieved successfully");
        }

        public async Task<ApiResponse<List<CategoryBreakdownDto>>> GetTopCategoriesAsync(string type, int count = 5)
        {
            if (type.ToLower() == "income")
            {
                var totalIncome = await _context.Incomes.Where(i => i.IsActive).SumAsync(i => i.Amount);

                var topCategories = await _context.Incomes
                    .Where(i => i.IsActive)
                    .Include(i => i.Category)
                    .GroupBy(i => new { i.CategoryId, i.Category.Name })
                    .Select(g => new CategoryBreakdownDto
                    {
                        CategoryId = g.Key.CategoryId,
                        CategoryName = g.Key.Name,
                        Total = g.Sum(i => i.Amount),
                        Count = g.Count(),
                        Percentage = totalIncome > 0 ? (g.Sum(i => i.Amount) / totalIncome) * 100 : 0
                    })
                    .OrderByDescending(c => c.Total)
                    .Take(count)
                    .ToListAsync();

                return ApiResponse<List<CategoryBreakdownDto>>.SuccessResponse(topCategories, "Top income categories retrieved");
            }
            else if (type.ToLower() == "expense")
            {
                var totalExpense = await _context.Expenses.Where(e => e.IsActive).SumAsync(e => e.Amount);

                var topCategories = await _context.Expenses
                    .Where(e => e.IsActive)
                    .Include(e => e.Category)
                    .GroupBy(e => new { e.CategoryId, e.Category.Name })
                    .Select(g => new CategoryBreakdownDto
                    {
                        CategoryId = g.Key.CategoryId,
                        CategoryName = g.Key.Name,
                        Total = g.Sum(e => e.Amount),
                        Count = g.Count(),
                        Percentage = totalExpense > 0 ? (g.Sum(e => e.Amount) / totalExpense) * 100 : 0
                    })
                    .OrderByDescending(c => c.Total)
                    .Take(count)
                    .ToListAsync();

                return ApiResponse<List<CategoryBreakdownDto>>.SuccessResponse(topCategories, "Top expense categories retrieved");
            }

            return ApiResponse<List<CategoryBreakdownDto>>.FailureResponse("Invalid type. Use 'income' or 'expense'", 400);
        }

        public async Task<ApiResponse<List<RecentTransactionDto>>> GetRecentTransactionsAsync(int count = 10)
        {
            var recentTransactions = await _context.Incomes
                .Where(i => i.IsActive)
                .Include(i => i.Category)
                .Select(i => new RecentTransactionDto
                {
                    Id = i.Id,
                    Type = "Income",
                    Amount = i.Amount,
                    Description = i.Source,
                    CategoryName = i.Category.Name,
                    Date = i.Date
                })
                .Union(_context.Expenses
                    .Where(e => e.IsActive)
                    .Include(e => e.Category)
                    .Select(e => new RecentTransactionDto
                    {
                        Id = e.Id,
                        Type = "Expense",
                        Amount = e.Amount,
                        Description = e.Description,
                        CategoryName = e.Category.Name,
                        Date = e.Date
                    }))
                .OrderByDescending(t => t.Date)
                .Take(count)
                .ToListAsync();

            return ApiResponse<List<RecentTransactionDto>>.SuccessResponse(recentTransactions, "Recent transactions retrieved");
        }
    }
}