namespace SmartFinance.API.Modules.Finance.DTOs;

public class DashboardSummaryDto
{
    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
    public decimal Balance => TotalIncome - TotalExpense;
    public decimal TotalLoanAmount { get; set; }
    public decimal RemainingLoanAmount { get; set; }
    public decimal PaidLoanAmount => TotalLoanAmount - RemainingLoanAmount;

    public int IncomeCount { get; set; }
    public int ExpenseCount { get; set; }
    public int ActiveLoanCount { get; set; }
    public int OverdueLoanCount { get; set; }

    public List<MonthlySummaryDto> MonthlyBreakdown { get; set; }
    public List<CategoryBreakdownDto> TopIncomeCategories { get; set; }
    public List<CategoryBreakdownDto> TopExpenseCategories { get; set; }
    public List<RecentTransactionDto> RecentTransactions { get; set; }
}

public class MonthlySummaryDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public string MonthName => new DateTime(Year, Month, 1).ToString("MMMM");
    public decimal Income { get; set; }
    public decimal Expense { get; set; }
    public decimal Savings => Income - Expense;
    public int TransactionCount { get; set; }
}

public class CategoryBreakdownDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; }
    public decimal Total { get; set; }
    public int Count { get; set; }
    public decimal Percentage { get; set; }
}

public class RecentTransactionDto
{
    public int Id { get; set; }
    public string Type { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; }
    public string CategoryName { get; set; }
    public DateTime Date { get; set; }
}

public class DateRangeDto
{
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int? Year { get; set; }
    public int? Month { get; set; }
}