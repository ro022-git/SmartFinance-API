using SmartFinance.API.Modules.Finance.DTOs;
using SmartFinance.API.Modules.Finance.Entities;
using SmartFinance.API.Modules.Finance.Repositories;
using SmartFinance.API.Shared;
using SmartFinance.API.Shared.Exceptions;

namespace SmartFinance.API.Modules.Finance.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }
    public async Task<ApiResponse<List<CategoryResponseDto>>> GetAllAsync()
    {
        var categories = await _categoryRepository.GetAllAsync();

        var response = categories.Select(c => new CategoryResponseDto
        {
            Id = c.Id,
            Name = c.Name,
            Type = c.Type,
            CreatedAt = c.CreatedAt
        }).ToList();

        return ApiResponse<List<CategoryResponseDto>>.SuccessResponse(response, "Categories retrieved successfully");
    }

    public async Task<ApiResponse<List<CategoryResponseDto>>> GetPublicCategoriesAsync()
    {

        var categories = await _categoryRepository.GetAllAsync();

        var response = categories
            .Where(c => c.Type == "Expense")
            .Select(c => new CategoryResponseDto
            {
                Id = c.Id,
                Name = c.Name,
            }).ToList();

        return ApiResponse<List<CategoryResponseDto>>.SuccessResponse(
            response, "Public categories retrieved");
    }
    public async Task<ApiResponse<CategoryResponseDto>> GetByIdAsync(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);

        if (category == null)
            throw new NotFoundException($"Category with ID {id} not found");

        var response = new CategoryResponseDto
        {
            Id = category.Id,
            Name = category.Name,
            Type = category.Type,
            CreatedAt = category.CreatedAt
        };

        return ApiResponse<CategoryResponseDto>.SuccessResponse(response, "Category retrieved successfully");
    }

    public async Task<ApiResponse<CategoryResponseDto>> CreateAsync(CreateCategoryDto dto)
    {
        var exists = await _categoryRepository.ExistsByNameAsync(dto.Name, dto.Type);
        if (exists)
            throw new BusinessRuleException($"Category '{dto.Name}' already exists for type {dto.Type}");

        var category = new Category
        {
            Name = dto.Name,
            Type = dto.Type
        };

        var created = await _categoryRepository.AddAsync(category);

        var response = new CategoryResponseDto
        {
            Id = created.Id,
            Name = created.Name,
            Type = created.Type,
            CreatedAt = created.CreatedAt
        };

        return ApiResponse<CategoryResponseDto>.SuccessResponse(response, "Category created successfully", 201);
    }

    public async Task<ApiResponse<CategoryResponseDto>> UpdateAsync(UpdateCategoryDto dto)
    {
        var category = await _categoryRepository.GetByIdAsync(dto.Id);
        if (category == null)
            return ApiResponse<CategoryResponseDto>.FailureResponse("Category not found", 404);

        var exists = await _categoryRepository.ExistsByNameAsync(dto.Name, category.Type);
        if (exists && category.Name.ToLower() != dto.Name.ToLower())
            return ApiResponse<CategoryResponseDto>.FailureResponse($"Category '{dto.Name}' already exists", 400);

        category.Name = dto.Name;

        var updated = await _categoryRepository.UpdateAsync(category);

        var response = new CategoryResponseDto
        {
            Id = updated.Id,
            Name = updated.Name,
            Type = updated.Type,
            CreatedAt = updated.CreatedAt
        };

        return ApiResponse<CategoryResponseDto>.SuccessResponse(response, "Category updated successfully");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var deleted = await _categoryRepository.DeleteAsync(id);

        if (!deleted)
            return ApiResponse<bool>.FailureResponse("Category not found", 404);

        return ApiResponse<bool>.SuccessResponse(true, "Category deleted successfully");
    }

    public async Task<ApiResponse<List<CategoryResponseDto>>> GetByTypeAsync(string type)
    {
        var categories = await _categoryRepository.GetByTypeAsync(type);

        var response = categories.Select(c => new CategoryResponseDto
        {
            Id = c.Id,
            Name = c.Name,
            Type = c.Type,
            CreatedAt = c.CreatedAt
        }).ToList();

        return ApiResponse<List<CategoryResponseDto>>.SuccessResponse(response, $"Categories of type {type} retrieved successfully");
    }
}
