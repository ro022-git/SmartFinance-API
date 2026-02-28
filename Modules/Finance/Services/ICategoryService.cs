using SmartFinance.API.Modules.Finance.DTOs;
using SmartFinance.API.Shared;

namespace SmartFinance.API.Modules.Finance.Services;

public interface ICategoryService
{
    Task<ApiResponse<List<CategoryResponseDto>>> GetAllAsync();
    Task<ApiResponse<List<CategoryResponseDto>>> GetPublicCategoriesAsync();
    Task<ApiResponse<CategoryResponseDto>> GetByIdAsync(int id);
    Task<ApiResponse<CategoryResponseDto>> CreateAsync(CreateCategoryDto dto);
    Task<ApiResponse<CategoryResponseDto>> UpdateAsync(UpdateCategoryDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
    Task<ApiResponse<List<CategoryResponseDto>>> GetByTypeAsync(string type);

}
