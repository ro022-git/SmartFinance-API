using Microsoft.EntityFrameworkCore;
using SmartFinance.API.Infrastructure.Data;
using SmartFinance.API.Modules.Finance.Entities;

namespace SmartFinance.API.Modules.Finance.Repositories;

public class LoanRepository : ILoanRepository
{
    private readonly AppDbContext _context;

    public LoanRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Loan?> GetByIdAsync(int id)
    {
        return await _context.Loans
            .Include(l => l.Payments)
            .FirstOrDefaultAsync(l => l.Id == id && l.IsActive);
    }

    public async Task<IEnumerable<Loan>> GetAllAsync()
    {
        return await _context.Loans
            .Include(l => l.Payments)
            .Where(l => l.IsActive)
            .OrderBy(l => l.DueDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Loan>> GetActiveLoansAsync()
    {
        return await _context.Loans
            .Include(l => l.Payments)
            .Where(l => l.IsActive && l.RemainingAmount > 0)
            .OrderBy(l => l.DueDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Loan>> GetOverdueLoansAsync()
    {
        var today = DateTime.UtcNow.Date;
        return await _context.Loans
            .Include(l => l.Payments)
            .Where(l => l.IsActive && l.RemainingAmount > 0 && l.DueDate.Date < today)
            .OrderBy(l => l.DueDate)
            .ToListAsync();
    }

    public async Task<Loan> AddAsync(Loan loan)
    {
        loan.CreatedAt = DateTime.UtcNow;
        loan.IsActive = true;
        loan.RemainingAmount = loan.TotalAmount;

        await _context.Loans.AddAsync(loan);
        await _context.SaveChangesAsync();

        return loan;
    }

    public async Task<Loan> UpdateAsync(Loan loan)
    {
        loan.UpdatedAt = DateTime.UtcNow;
        _context.Loans.Update(loan);
        await _context.SaveChangesAsync();

        return loan;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var loan = await GetByIdAsync(id);
        if (loan == null)
            return false;

        if (loan.Payments != null && loan.Payments.Any(p => p.IsActive))
        {
            loan.IsActive = false;
            loan.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        _context.Loans.Remove(loan);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<decimal> GetTotalLoanAmountAsync()
    {
        return await _context.Loans
            .Where(l => l.IsActive)
            .SumAsync(l => l.TotalAmount);
    }

    public async Task<decimal> GetTotalRemainingAmountAsync()
    {
        return await _context.Loans
            .Where(l => l.IsActive)
            .SumAsync(l => l.RemainingAmount);
    }

    public async Task<decimal> GetTotalPaidAmountAsync()
    {
        return await _context.Loans
            .Where(l => l.IsActive)
            .SumAsync(l => l.TotalAmount - l.RemainingAmount);
    }
}