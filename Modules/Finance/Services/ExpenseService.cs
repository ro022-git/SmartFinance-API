using SmartFinance.API.Modules.Finance.DTOs;
using SmartFinance.API.Modules.Finance.Entities;
using SmartFinance.API.Modules.Finance.Repositories;
using SmartFinance.API.Shared;
using SmartFinance.API.Shared.Exceptions;

namespace SmartFinance.API.Modules.Finance.Services
{
    public class ExpenseService : IExpenseService
    {
        private readonly IExpenseRepository _expenseRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ILoanRepository _loanRepository;

        public ExpenseService(
            IExpenseRepository expenseRepository,
            ICategoryRepository categoryRepository,
            ILoanRepository loanRepository)
        {
            _expenseRepository = expenseRepository;
            _categoryRepository = categoryRepository;
            _loanRepository = loanRepository;
        }

        public async Task<ApiResponse<List<ExpenseResponseDto>>> GetAllAsync()
        {
            var expenses = await _expenseRepository.GetAllAsync();

            var response = expenses.Select(e => new ExpenseResponseDto
            {
                Id = e.Id,
                Amount = e.Amount,
                Description = e.Description,
                Date = e.Date,
                CategoryId = e.CategoryId,
                CategoryName = e.Category?.Name,
                LoanId = e.LoanId,
                LoanName = e.Loan?.LenderName,
                CreatedAt = e.CreatedAt
            }).ToList();

            return ApiResponse<List<ExpenseResponseDto>>.SuccessResponse(response, "Expenses retrieved successfully");
        }

        public async Task<ApiResponse<ExpenseResponseDto>> GetByIdAsync(int id)
        {
            var expense = await _expenseRepository.GetByIdAsync(id);

            if (expense == null)
                throw new NotFoundException($"Expense with ID {id} not found");

            var response = new ExpenseResponseDto
            {
                Id = expense.Id,
                Amount = expense.Amount,
                Description = expense.Description,
                Date = expense.Date,
                CategoryId = expense.CategoryId,
                CategoryName = expense.Category?.Name,
                LoanId = expense.LoanId,
                LoanName = expense.Loan?.LenderName,
                CreatedAt = expense.CreatedAt
            };

            return ApiResponse<ExpenseResponseDto>.SuccessResponse(response, "Expense retrieved successfully");
        }

        public async Task<ApiResponse<ExpenseResponseDto>> CreateAsync(CreateExpenseDto dto)
        {
            var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);
            if (category == null)
                throw new NotFoundException($"Category with ID {dto.CategoryId} not found");

            if (category.Type != "Expense")
                throw new BusinessRuleException($"Category '{category.Name}' is of type '{category.Type}'. Expense requires an Expense category.");

            if (dto.LoanId.HasValue)
            {
                var loan = await _loanRepository.GetByIdAsync(dto.LoanId.Value);
                if (loan == null)
                    throw new NotFoundException($"Loan with ID {dto.LoanId} not found");

                if (loan.RemainingAmount < dto.Amount)
                {
                    throw new BusinessRuleException(
                        $"Cannot add expense. Loan remaining amount (₹{loan.RemainingAmount}) " +
                        $"is less than expense amount (₹{dto.Amount}). " +
                        $"Maximum allowed expense for this loan is ₹{loan.RemainingAmount}"
                    );
                }

                loan.RemainingAmount -= dto.Amount;
                await _loanRepository.UpdateAsync(loan);
            }

            var expense = new Expense
            {
                Amount = dto.Amount,
                Description = dto.Description,
                Date = dto.Date,
                CategoryId = dto.CategoryId,
                LoanId = dto.LoanId
            };

            var created = await _expenseRepository.AddAsync(expense);

            if (dto.LoanId.HasValue)
            {
                var loan = await _loanRepository.GetByIdAsync(dto.LoanId.Value);
                loan.RemainingAmount -= dto.Amount;
                await _loanRepository.UpdateAsync(loan);
            }

            created.Category = category;

            var response = new ExpenseResponseDto
            {
                Id = created.Id,
                Amount = created.Amount,
                Description = created.Description,
                Date = created.Date,
                CategoryId = created.CategoryId,
                CategoryName = category.Name,
                LoanId = created.LoanId,
                CreatedAt = created.CreatedAt
            };

            return ApiResponse<ExpenseResponseDto>.SuccessResponse(response, "Expense created successfully", 201);
        }

        public async Task<ApiResponse<ExpenseResponseDto>> UpdateAsync(UpdateExpenseDto dto)
        {
            var expense = await _expenseRepository.GetByIdAsync(dto.Id);
            if (expense == null)
                throw new NotFoundException($"Expense with ID {dto.Id} not found");

            if (expense.CategoryId != dto.CategoryId)
            {
                var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);
                if (category == null)
                    throw new NotFoundException($"Category with ID {dto.CategoryId} not found");

                if (category.Type != "Expense")
                    throw new BusinessRuleException($"Category '{category.Name}' is of type '{category.Type}'. Expense requires an Expense category.");

                expense.Category = category;
            }

            if (expense.LoanId.HasValue && expense.Amount != dto.Amount)
            {
                var loan = await _loanRepository.GetByIdAsync(expense.LoanId.Value);
                if (loan != null)
                {
                    decimal newRemaining = loan.RemainingAmount + expense.Amount - dto.Amount;

                    if (newRemaining < 0)
                    {
                        throw new BusinessRuleException(
                            $"Cannot update expense. This would make loan remaining amount negative (₹{newRemaining}). " +
                            $"Maximum allowed expense update is ₹{loan.RemainingAmount + expense.Amount}"
                        );
                    }

                    loan.RemainingAmount = newRemaining;
                    await _loanRepository.UpdateAsync(loan);
                }
            }
            else if (expense.LoanId.HasValue && expense.Amount != dto.Amount)
            {
                var loan = await _loanRepository.GetByIdAsync(expense.LoanId.Value);
                if (loan != null)
                {
                    loan.RemainingAmount += (expense.Amount - dto.Amount);
                    await _loanRepository.UpdateAsync(loan);
                }
            }

            expense.Amount = dto.Amount;
            expense.Description = dto.Description;
            expense.Date = dto.Date;
            expense.CategoryId = dto.CategoryId;
            expense.LoanId = dto.LoanId;

            var updated = await _expenseRepository.UpdateAsync(expense);

            var response = new ExpenseResponseDto
            {
                Id = updated.Id,
                Amount = updated.Amount,
                Description = updated.Description,
                Date = updated.Date,
                CategoryId = updated.CategoryId,
                CategoryName = updated.Category?.Name,
                LoanId = updated.LoanId,
                CreatedAt = updated.CreatedAt
            };

            return ApiResponse<ExpenseResponseDto>.SuccessResponse(response, "Expense updated successfully");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var expense = await _expenseRepository.GetByIdAsync(id);
            if (expense == null)
                throw new NotFoundException($"Expense with ID {id} not found");

            if (expense.LoanId.HasValue)
            {
                var loan = await _loanRepository.GetByIdAsync(expense.LoanId.Value);
                if (loan != null)
                {
                    loan.RemainingAmount += expense.Amount;
                    await _loanRepository.UpdateAsync(loan);
                }
            }

            var deleted = await _expenseRepository.DeleteAsync(id);

            return ApiResponse<bool>.SuccessResponse(true, "Expense deleted successfully");
        }

        public async Task<ApiResponse<List<ExpenseResponseDto>>> GetByDateRangeAsync(DateTime start, DateTime end)
        {
            var expenses = await _expenseRepository.GetByDateRangeAsync(start, end);

            var response = expenses.Select(e => new ExpenseResponseDto
            {
                Id = e.Id,
                Amount = e.Amount,
                Description = e.Description,
                Date = e.Date,
                CategoryId = e.CategoryId,
                CategoryName = e.Category?.Name,
                LoanId = e.LoanId,
                CreatedAt = e.CreatedAt
            }).ToList();

            return ApiResponse<List<ExpenseResponseDto>>.SuccessResponse(response, "Expenses retrieved successfully");
        }

        public async Task<ApiResponse<List<ExpenseResponseDto>>> GetByCategoryAsync(int categoryId)
        {
            var expenses = await _expenseRepository.GetByCategoryAsync(categoryId);

            var response = expenses.Select(e => new ExpenseResponseDto
            {
                Id = e.Id,
                Amount = e.Amount,
                Description = e.Description,
                Date = e.Date,
                CategoryId = e.CategoryId,
                CategoryName = e.Category?.Name,
                LoanId = e.LoanId,
                CreatedAt = e.CreatedAt
            }).ToList();

            return ApiResponse<List<ExpenseResponseDto>>.SuccessResponse(response, "Expenses retrieved successfully");
        }

        public async Task<ApiResponse<List<ExpenseResponseDto>>> GetByLoanAsync(int loanId)
        {
            var expenses = await _expenseRepository.GetByLoanAsync(loanId);

            var response = expenses.Select(e => new ExpenseResponseDto
            {
                Id = e.Id,
                Amount = e.Amount,
                Description = e.Description,
                Date = e.Date,
                CategoryId = e.CategoryId,
                CategoryName = e.Category?.Name,
                LoanId = e.LoanId,
                CreatedAt = e.CreatedAt
            }).ToList();

            return ApiResponse<List<ExpenseResponseDto>>.SuccessResponse(response, "Expenses retrieved successfully");
        }

        public async Task<ApiResponse<decimal>> GetTotalExpenseAsync(DateTime? start = null, DateTime? end = null)
        {
            var total = await _expenseRepository.GetTotalExpenseAsync(start, end);
            return ApiResponse<decimal>.SuccessResponse(total, "Total expense calculated successfully");
        }
    }
}
