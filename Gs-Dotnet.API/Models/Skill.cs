using System.ComponentModel.DataAnnotations;

namespace GsDotnet.API.Models;

public class Skill
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string? Description { get; set; }
    
    public SkillCategory Category { get; set; }
    
    public SkillLevel Level { get; set; }
    
    public bool InDemand { get; set; }
    
    public bool FutureProof { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? UpdatedAt { get; set; }
}

public enum SkillCategory
{
    Technology,
    AI_ML,
    SoftSkills,
    Leadership,
    DataScience,
    Cloud,
    Cybersecurity,
    Other
}

public enum SkillLevel
{
    Beginner,
    Intermediate,
    Advanced,
    Expert
}

