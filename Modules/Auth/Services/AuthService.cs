using SmartFinance.API.Modules.Auth.DTOs;
using SmartFinance.API.Modules.Auth.Entities;
using SmartFinance.API.Modules.Auth.Repositories;
using SmartFinance.API.Shared;
using SmartFinance.API.Shared.Exceptions;
using System.Security.Cryptography;
using System.Text;

namespace SmartFinance.API.Modules.Auth.Services;

public class AuthService : IAuthService
{
    private readonly IAuthRepository _authRepository;
    private readonly ITokenService _tokenService;
    public AuthService(IAuthRepository authRepository, ITokenService tokenService)
    {
        _authRepository = authRepository;
        _tokenService = tokenService;
    }

    public async Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterDto dto)
    {
        var exists = await _authRepository.UserExistsAsync(dto.Username, dto.Email);
        if (exists)
            throw new BusinessRuleException("Username or email already exists");

        CreatePasswordHash(dto.Password, out byte[] passwordHash, out byte[] passwordSalt);

        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            PasswordHash = Convert.ToBase64String(passwordHash) + ":" + Convert.ToBase64String(passwordSalt)
        };

        var created = await _authRepository.CreateUserAsync(user);

        Console.WriteLine($"User {created.Username} created with role: {created.Role}");

        var token = _tokenService.GenerateToken(created);

        var response = new AuthResponseDto
        {
            Id = created.Id,
            Username = created.Username,
            Email = created.Email,
            Role = created.Role,
            Token = token,
            Expiry = DateTime.UtcNow.AddMinutes(60)
        };

        return ApiResponse<AuthResponseDto>.SuccessResponse(response, "Registration successful", 201);
    }

    public async Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto)
    {
        var user = await _authRepository.GetUserByUsernameAsync(dto.Username);
        if (user == null)
            throw new UnauthorizedException("Invalid username or password");

        if (!VerifyPasswordHash(dto.Password, user.PasswordHash))
            throw new UnauthorizedException("Invalid username or password");

        var token = _tokenService.GenerateToken(user);

        var response = new AuthResponseDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            Token = token,
            Expiry = DateTime.UtcNow.AddMinutes(60)
        };

        return ApiResponse<AuthResponseDto>.SuccessResponse(response, "Login successful");
    }

    private void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
    {
        using var hmac = new HMACSHA512();
        passwordSalt = hmac.Key;
        passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
    }

    private bool VerifyPasswordHash(string password, string storedHash)
    {
        var parts = storedHash.Split(':');
        var hash = Convert.FromBase64String(parts[0]);
        var salt = Convert.FromBase64String(parts[1]);

        using var hmac = new HMACSHA512(salt);
        var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));

        return computedHash.SequenceEqual(hash);
    }
}
