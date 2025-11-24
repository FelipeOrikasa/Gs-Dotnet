using System.ComponentModel.DataAnnotations;

namespace GsDotnet.API.Models;

public class User
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Username { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(255)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    public string PasswordHash { get; set; } = string.Empty;
    
    [MaxLength(100)]
    public string? FullName { get; set; }
    
    [MaxLength(50)]
    public string? CurrentPosition { get; set; }
    
    public int? YearsOfExperience { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? UpdatedAt { get; set; }
    
    public UserRole Role { get; set; } = UserRole.User;
    
    // Navigation properties
    public virtual ICollection<Wellbeing> WellbeingRecords { get; set; } = new List<Wellbeing>();
    public virtual ICollection<CareerPrediction> CareerPredictions { get; set; } = new List<CareerPrediction>();
}

public enum UserRole
{
    User,
    Admin,
    HR,
    Mentor
}

