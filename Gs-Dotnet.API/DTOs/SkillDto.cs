using System.ComponentModel.DataAnnotations;
using GsDotnet.API.Models;

namespace GsDotnet.API.DTOs;

public class SkillDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public SkillCategory Category { get; set; }
    public SkillLevel Level { get; set; }
    public bool InDemand { get; set; }
    public bool FutureProof { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateSkillDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string? Description { get; set; }
    
    public SkillCategory Category { get; set; }
    
    public SkillLevel Level { get; set; }
    
    public bool InDemand { get; set; }
    
    public bool FutureProof { get; set; }
}

public class UpdateSkillDto
{
    [MaxLength(100)]
    public string? Name { get; set; }
    
    [MaxLength(500)]
    public string? Description { get; set; }
    
    public SkillCategory? Category { get; set; }
    
    public SkillLevel? Level { get; set; }
    
    public bool? InDemand { get; set; }
    
    public bool? FutureProof { get; set; }
}

