using System.ComponentModel.DataAnnotations;
using GsDotnet.API.Models;

namespace GsDotnet.API.DTOs;

public class UserDto
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string? CurrentPosition { get; set; }
    public int? YearsOfExperience { get; set; }
    public UserRole Role { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateUserDto
{
    [Required]
    [MaxLength(100)]
    public string Username { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    [MinLength(6)]
    public string Password { get; set; } = string.Empty;
    
    [MaxLength(100)]
    public string? FullName { get; set; }
    
    [MaxLength(50)]
    public string? CurrentPosition { get; set; }
    
    public int? YearsOfExperience { get; set; }
    
    public UserRole Role { get; set; } = UserRole.User;
}

public class UpdateUserDto
{
    [MaxLength(100)]
    public string? FullName { get; set; }
    
    [MaxLength(50)]
    public string? CurrentPosition { get; set; }
    
    public int? YearsOfExperience { get; set; }
}

public class LoginDto
{
    [Required]
    public string Username { get; set; } = string.Empty;
    
    [Required]
    public string Password { get; set; } = string.Empty;
}

public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public UserDto User { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
}

