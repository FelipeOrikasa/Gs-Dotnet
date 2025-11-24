using GsDotnet.API.DTOs;

namespace GsDotnet.API.Services;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginDto loginDto);
    Task<UserDto?> RegisterAsync(CreateUserDto createUserDto);
    string GenerateJwtToken(UserDto user);
}

