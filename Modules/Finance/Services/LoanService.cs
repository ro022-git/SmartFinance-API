using SmartFinance.API.Modules.Finance.DTOs;
using SmartFinance.API.Modules.Finance.Entities;
using SmartFinance.API.Modules.Finance.Repositories;
using SmartFinance.API.Shared;
using SmartFinance.API.Shared.Exceptions;

namespace SmartFinance.API.Modules.Finance.Services;

public class LoanService : ILoanService
{
    private readonly ILoanRepository _loanRepository;
    private readonly IExpenseRepository _expenseRepository;

    public LoanService(ILoanRepository loanRepository, IExpenseRepository expenseRepository)
    {
        _loanRepository = loanRepository;
        _expenseRepository = expenseRepository;
    }

    public async Task<ApiResponse<List<LoanResponseDto>>> GetAllAsync()
    {
        var loans = await _loanRepository.GetAllAsync();

        var response = loans.Select(l => new LoanResponseDto
        {
            Id = l.Id,
            LenderName = l.LenderName,
            TotalAmount = l.TotalAmount,
            RemainingAmount = l.RemainingAmount,
            DueDate = l.DueDate,
            PaymentCount = l.Payments?.Count(p => p.IsActive) ?? 0,
            CreatedAt = l.CreatedAt
        }).ToList();

        return ApiResponse<List<LoanResponseDto>>.SuccessResponse(response, "Loans retrieved successfully");
    }

    public async Task<ApiResponse<LoanResponseDto>> GetByIdAsync(int id)
    {
        var loan = await _loanRepository.GetByIdAsync(id);

        if (loan == null)
            throw new NotFoundException($"Loan with ID {id} not found");

        var response = new LoanResponseDto
        {
            Id = loan.Id,
            LenderName = loan.LenderName,
            TotalAmount = loan.TotalAmount,
            RemainingAmount = loan.RemainingAmount,
            DueDate = loan.DueDate,
            PaymentCount = loan.Payments?.Count(p => p.IsActive) ?? 0,
            CreatedAt = loan.CreatedAt
        };

        return ApiResponse<LoanResponseDto>.SuccessResponse(response, "Loan retrieved successfully");
    }

    public async Task<ApiResponse<LoanResponseDto>> CreateAsync(CreateLoanDto dto)
    {
        var loan = new Loan
        {
            LenderName = dto.LenderName,
            TotalAmount = dto.TotalAmount,
            RemainingAmount = dto.TotalAmount,
            DueDate = dto.DueDate
        };

        var created = await _loanRepository.AddAsync(loan);

        var response = new LoanResponseDto
        {
            Id = created.Id,
            LenderName = created.LenderName,
            TotalAmount = created.TotalAmount,
            RemainingAmount = created.RemainingAmount,
            DueDate = created.DueDate,
            PaymentCount = 0,
            CreatedAt = created.CreatedAt
        };

        return ApiResponse<LoanResponseDto>.SuccessResponse(response, "Loan created successfully", 201);
    }

    public async Task<ApiResponse<LoanResponseDto>> UpdateAsync(UpdateLoanDto dto)
    {
        var loan = await _loanRepository.GetByIdAsync(dto.Id);
        if (loan == null)
            throw new NotFoundException($"Loan with ID {dto.Id} not found");

        var totalPaid = loan.Payments?.Where(p => p.IsActive).Sum(p => p.Amount) ?? 0;

        if (dto.TotalAmount < totalPaid)
        {
            throw new BusinessRuleException(
                $"Cannot reduce loan total amount to ₹{dto.TotalAmount} " +
                $"because ₹{totalPaid} has already been paid."
            );
        }

        loan.LenderName = dto.LenderName;
        loan.TotalAmount = dto.TotalAmount;
        loan.RemainingAmount = dto.TotalAmount - totalPaid;
        loan.DueDate = dto.DueDate;

        var updated = await _loanRepository.UpdateAsync(loan);

        var response = new LoanResponseDto
        {
            Id = updated.Id,
            LenderName = updated.LenderName,
            TotalAmount = updated.TotalAmount,
            RemainingAmount = updated.RemainingAmount,
            DueDate = updated.DueDate,
            PaymentCount = loan.Payments?.Count(p => p.IsActive) ?? 0,
            CreatedAt = updated.CreatedAt
        };

        return ApiResponse<LoanResponseDto>.SuccessResponse(response, "Loan updated successfully");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var loan = await _loanRepository.GetByIdAsync(id);
        if (loan == null)
            throw new NotFoundException($"Loan with ID {id} not found");

        if (loan.Payments != null && loan.Payments.Any(p => p.IsActive))
        {
            throw new BusinessRuleException("Cannot delete loan with existing payments. Please delete payments first.");
        }

        var deleted = await _loanRepository.DeleteAsync(id);

        return ApiResponse<bool>.SuccessResponse(true, "Loan deleted successfully");
    }

    public async Task<ApiResponse<List<LoanResponseDto>>> GetActiveLoansAsync()
    {
        var loans = await _loanRepository.GetActiveLoansAsync();

        var response = loans.Select(l => new LoanResponseDto
        {
            Id = l.Id,
            LenderName = l.LenderName,
            TotalAmount = l.TotalAmount,
            RemainingAmount = l.RemainingAmount,
            DueDate = l.DueDate,
            PaymentCount = l.Payments?.Count(p => p.IsActive) ?? 0,
            CreatedAt = l.CreatedAt
        }).ToList();

        return ApiResponse<List<LoanResponseDto>>.SuccessResponse(response, "Active loans retrieved successfully");
    }

    public async Task<ApiResponse<List<LoanResponseDto>>> GetOverdueLoansAsync()
    {
        var loans = await _loanRepository.GetOverdueLoansAsync();

        var response = loans.Select(l => new LoanResponseDto
        {
            Id = l.Id,
            LenderName = l.LenderName,
            TotalAmount = l.TotalAmount,
            RemainingAmount = l.RemainingAmount,
            DueDate = l.DueDate,
            PaymentCount = l.Payments?.Count(p => p.IsActive) ?? 0,
            CreatedAt = l.CreatedAt
        }).ToList();

        return ApiResponse<List<LoanResponseDto>>.SuccessResponse(response, "Overdue loans retrieved successfully");
    }

    public async Task<ApiResponse<LoanSummaryDto>> GetLoanSummaryAsync()
    {
        var activeLoans = await _loanRepository.GetActiveLoansAsync();
        var overdueLoans = await _loanRepository.GetOverdueLoansAsync();

        var summary = new LoanSummaryDto
        {
            TotalLoaned = await _loanRepository.GetTotalLoanAmountAsync(),
            TotalRemaining = await _loanRepository.GetTotalRemainingAmountAsync(),
            TotalPaid = await _loanRepository.GetTotalPaidAmountAsync(),
            ActiveLoanCount = activeLoans.Count(),
            OverdueLoanCount = overdueLoans.Count(),
            OverdueLoans = overdueLoans.Select(l => new LoanResponseDto
            {
                Id = l.Id,
                LenderName = l.LenderName,
                TotalAmount = l.TotalAmount,
                RemainingAmount = l.RemainingAmount,
                DueDate = l.DueDate,
                PaymentCount = l.Payments?.Count(p => p.IsActive) ?? 0
            }).ToList()
        };

        return ApiResponse<LoanSummaryDto>.SuccessResponse(summary, "Loan summary retrieved successfully");
    }

    public async Task<ApiResponse<List<ExpenseResponseDto>>> GetLoanPaymentsAsync(int loanId)
    {
        var loan = await _loanRepository.GetByIdAsync(loanId);
        if (loan == null)
            throw new NotFoundException($"Loan with ID {loanId} not found");

        var payments = await _expenseRepository.GetByLoanAsync(loanId);

        var response = payments.Select(e => new ExpenseResponseDto
        {
            Id = e.Id,
            Amount = e.Amount,
            Description = e.Description,
            Date = e.Date,
            CategoryId = e.CategoryId,
            CategoryName = e.Category?.Name,
            CreatedAt = e.CreatedAt
        }).ToList();

        return ApiResponse<List<ExpenseResponseDto>>.SuccessResponse(response, "Loan payments retrieved successfully");
    }
}
