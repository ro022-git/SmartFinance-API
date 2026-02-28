using Microsoft.EntityFrameworkCore;
using SmartFinance.API.Infrastructure.Data;
using SmartFinance.API.Modules.Finance.Entities;

namespace SmartFinance.API.Modules.Finance.Repositories;

public class ExpenseRepository : IExpenseRepository
{
    private readonly AppDbContext _context;

    public ExpenseRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Expense?> GetByIdAsync(int id)
    {
        return await _context.Expenses
            .Include(e => e.Category)
            .Include(e => e.Loan)
            .FirstOrDefaultAsync(e => e.Id == id && e.IsActive);
    }

    public async Task<IEnumerable<Expense>> GetAllAsync()
    {
        return await _context.Expenses
            .Include(e => e.Category)
            .Include(e => e.Loan)
            .Where(e => e.IsActive)
            .OrderByDescending(e => e.Date)
            .ToListAsync();
    }

    public async Task<Expense> AddAsync(Expense expense)
    {
        expense.CreatedAt = DateTime.UtcNow;
        expense.IsActive = true;

        await _context.Expenses.AddAsync(expense);
        await _context.SaveChangesAsync();

        return expense;
    }

    public async Task<Expense> UpdateAsync(Expense expense)
    {
        expense.UpdatedAt = DateTime.UtcNow;
        _context.Expenses.Update(expense);
        await _context.SaveChangesAsync();

        return expense;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var expense = await GetByIdAsync(id);
        if (expense == null)
            return false;

        expense.IsActive = false;
        expense.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<Expense>> GetByDateRangeAsync(DateTime start, DateTime end)
    {
        return await _context.Expenses
            .Include(e => e.Category)
            .Include(e => e.Loan)
            .Where(e => e.IsActive && e.Date >= start && e.Date <= end)
            .OrderByDescending(e => e.Date)
            .ToListAsync();
    }

    public async Task<IEnumerable<Expense>> GetByCategoryAsync(int categoryId)
    {
        return await _context.Expenses
            .Include(e => e.Category)
            .Include(e => e.Loan)
            .Where(e => e.IsActive && e.CategoryId == categoryId)
            .OrderByDescending(e => e.Date)
            .ToListAsync();
    }

    public async Task<IEnumerable<Expense>> GetByLoanAsync(int loanId)
    {
        return await _context.Expenses
            .Include(e => e.Category)
            .Include(e => e.Loan)
            .Where(e => e.IsActive && e.LoanId == loanId)
            .OrderByDescending(e => e.Date)
            .ToListAsync();
    }

    public async Task<decimal> GetTotalExpenseAsync(DateTime? start = null, DateTime? end = null)
    {
        var query = _context.Expenses.Where(e => e.IsActive);

        if (start.HasValue)
            query = query.Where(e => e.Date >= start.Value);
        if (end.HasValue)
            query = query.Where(e => e.Date <= end.Value);

        return await query.SumAsync(e => e.Amount);
    }
}