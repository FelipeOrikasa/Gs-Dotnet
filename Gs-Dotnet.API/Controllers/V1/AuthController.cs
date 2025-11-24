using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GsDotnet.API.Data;
using GsDotnet.API.DTOs;
using GsDotnet.API.Services;

namespace GsDotnet.API.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ApplicationDbContext context, ILogger<AuthController> logger)
    {
        _authService = authService;
        _context = context;
        _logger = logger;
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<LoginResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<LoginResponseDto>>> Login([FromBody] LoginDto loginDto)
    {
        var result = await _authService.LoginAsync(loginDto);

        if (result == null)
        {
            return Unauthorized(ApiResponse<object>.ErrorResponse("Invalid username or password"));
        }

        var links = new List<LinkDto>
        {
            new() { Href = $"/api/v1/users/{result.User.Id}", Rel = "self", Method = "GET" },
            new() { Href = "/api/v1/skills", Rel = "skills", Method = "GET" },
            new() { Href = "/api/v1/career-paths", Rel = "career-paths", Method = "GET" }
        };

        return Ok(ApiResponse<LoginResponseDto>.SuccessResponse(result, "Login successful", links));
    }

    [HttpPost("register")]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<UserDto>>> Register([FromBody] CreateUserDto createUserDto)
    {
        var result = await _authService.RegisterAsync(createUserDto);

        if (result == null)
        {
            return BadRequest(ApiResponse<object>.ErrorResponse("Username or email already exists"));
        }

        var links = new List<LinkDto>
        {
            new() { Href = $"/api/v1/users/{result.Id}", Rel = "self", Method = "GET" },
            new() { Href = "/api/v1/auth/login", Rel = "login", Method = "POST" }
        };

        return CreatedAtAction(
            nameof(GetUser),
            new { id = result.Id, version = "1.0" },
            ApiResponse<UserDto>.SuccessResponse(result, "User registered successfully", links));
    }

    [HttpGet("users/{id}")]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetUser(int id)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
        {
            return NotFound(ApiResponse<UserDto>.ErrorResponse("User not found"));
        }

        var userDto = new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            FullName = user.FullName,
            CurrentPosition = user.CurrentPosition,
            YearsOfExperience = user.YearsOfExperience,
            Role = user.Role,
            CreatedAt = user.CreatedAt
        };

        var links = new List<LinkDto>
        {
            new() { Href = $"/api/v1/auth/users/{id}", Rel = "self", Method = "GET" },
            new() { Href = "/api/v1/skills", Rel = "skills", Method = "GET" },
            new() { Href = "/api/v1/career-paths", Rel = "career-paths", Method = "GET" }
        };

        return Ok(ApiResponse<UserDto>.SuccessResponse(userDto, "User retrieved successfully", links));
    }
}

