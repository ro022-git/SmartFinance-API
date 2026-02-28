using SmartFinance.API.Modules.Finance.DTOs;
using SmartFinance.API.Modules.Finance.Entities;
using SmartFinance.API.Modules.Finance.Repositories;
using SmartFinance.API.Shared;
using SmartFinance.API.Shared.Exceptions;

namespace SmartFinance.API.Modules.Finance.Services;

public class IncomeService : IIncomeService
{
    private readonly IIncomeRepository _incomeRepository;
    private readonly ICategoryRepository _categoryRepository;

    public IncomeService(IIncomeRepository incomeRepository, ICategoryRepository categoryRepository)
    {
        _incomeRepository = incomeRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<ApiResponse<List<IncomeResponseDto>>> GetAllAsync()
    {
        var incomes = await _incomeRepository.GetAllAsync();

        var response = incomes.Select(i => new IncomeResponseDto
        {
            Id = i.Id,
            Amount = i.Amount,
            Source = i.Source,
            Date = i.Date,
            CategoryId = i.CategoryId,
            CategoryName = i.Category?.Name,
            CreatedAt = i.CreatedAt
        }).ToList();

        return ApiResponse<List<IncomeResponseDto>>.SuccessResponse(response, "Incomes retrieved successfully");
    }

    public async Task<ApiResponse<IncomeResponseDto>> GetByIdAsync(int id)
    {
        var income = await _incomeRepository.GetByIdAsync(id);

        if (income == null)
            throw new NotFoundException($"Income with ID {id} not found");

        var response = new IncomeResponseDto
        {
            Id = income.Id,
            Amount = income.Amount,
            Source = income.Source,
            Date = income.Date,
            CategoryId = income.CategoryId,
            CategoryName = income.Category?.Name,
            CreatedAt = income.CreatedAt
        };

        return ApiResponse<IncomeResponseDto>.SuccessResponse(response, "Income retrieved successfully");
    }

    public async Task<ApiResponse<IncomeResponseDto>> CreateAsync(CreateIncomeDto dto)
    {
        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);
        if (category == null)
            throw new NotFoundException($"Category with ID {dto.CategoryId} not found");

        if (category.Type != "Income")
            throw new BusinessRuleException($"Category '{category.Name}' is of type '{category.Type}'. Income requires an Income category.");

        var income = new Income
        {
            Amount = dto.Amount,
            Source = dto.Source,
            Date = dto.Date,
            CategoryId = dto.CategoryId
        };

        var created = await _incomeRepository.AddAsync(income);

        created.Category = category;

        var response = new IncomeResponseDto
        {
            Id = created.Id,
            Amount = created.Amount,
            Source = created.Source,
            Date = created.Date,
            CategoryId = created.CategoryId,
            CategoryName = category.Name,
            CreatedAt = created.CreatedAt
        };

        return ApiResponse<IncomeResponseDto>.SuccessResponse(response, "Income created successfully", 201);
    }

    public async Task<ApiResponse<IncomeResponseDto>> UpdateAsync(UpdateIncomeDto dto)
    {
        var income = await _incomeRepository.GetByIdAsync(dto.Id);
        if (income == null)
            throw new NotFoundException($"Income with ID {dto.Id} not found");

        if (income.CategoryId != dto.CategoryId)
        {
            var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);
            if (category == null)
                throw new NotFoundException($"Category with ID {dto.CategoryId} not found");

            if (category.Type != "Income")
                throw new BusinessRuleException($"Category '{category.Name}' is of type '{category.Type}'. Income requires an Income category.");

            income.Category = category;
        }

        income.Amount = dto.Amount;
        income.Source = dto.Source;
        income.Date = dto.Date;
        income.CategoryId = dto.CategoryId;

        var updated = await _incomeRepository.UpdateAsync(income);

        var categoryName = updated.Category?.Name;
        if (categoryName == null && updated.CategoryId > 0)
        {
            var cat = await _categoryRepository.GetByIdAsync(updated.CategoryId);
            categoryName = cat?.Name;
        }

        var response = new IncomeResponseDto
        {
            Id = updated.Id,
            Amount = updated.Amount,
            Source = updated.Source,
            Date = updated.Date,
            CategoryId = updated.CategoryId,
            CategoryName = categoryName,
            CreatedAt = updated.CreatedAt
        };

        return ApiResponse<IncomeResponseDto>.SuccessResponse(response, "Income updated successfully");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var deleted = await _incomeRepository.DeleteAsync(id);
        if (!deleted)
            throw new NotFoundException($"Income with ID {id} not found");

        return ApiResponse<bool>.SuccessResponse(true, "Income deleted successfully");
    }

    public async Task<ApiResponse<List<IncomeResponseDto>>> GetByDateRangeAsync(DateTime start, DateTime end)
    {
        var incomes = await _incomeRepository.GetByDateRangeAsync(start, end);

        var response = incomes.Select(i => new IncomeResponseDto
        {
            Id = i.Id,
            Amount = i.Amount,
            Source = i.Source,
            Date = i.Date,
            CategoryId = i.CategoryId,
            CategoryName = i.Category?.Name,
            CreatedAt = i.CreatedAt
        }).ToList();

        return ApiResponse<List<IncomeResponseDto>>.SuccessResponse(response, "Incomes retrieved successfully");
    }

    public async Task<ApiResponse<List<IncomeResponseDto>>> GetByCategoryAsync(int categoryId)
    {
        var incomes = await _incomeRepository.GetByCategoryAsync(categoryId);

        var response = incomes.Select(i => new IncomeResponseDto
        {
            Id = i.Id,
            Amount = i.Amount,
            Source = i.Source,
            Date = i.Date,
            CategoryId = i.CategoryId,
            CategoryName = i.Category?.Name,
            CreatedAt = i.CreatedAt
        }).ToList();

        return ApiResponse<List<IncomeResponseDto>>.SuccessResponse(response, "Incomes retrieved successfully");
    }

    public async Task<ApiResponse<decimal>> GetTotalIncomeAsync(DateTime? start = null, DateTime? end = null)
    {
        var total = await _incomeRepository.GetTotalIncomeAsync(start, end);
        return ApiResponse<decimal>.SuccessResponse(total, "Total income calculated successfully");
    }
}
