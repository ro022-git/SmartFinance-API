using SmartFinance.API.Modules.Auth.DTOs;
using SmartFinance.API.Shared;

namespace SmartFinance.API.Modules.Auth.Services;

public interface IAuthService
{
    Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterDto registerDto);
    Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto loginDto);
}
