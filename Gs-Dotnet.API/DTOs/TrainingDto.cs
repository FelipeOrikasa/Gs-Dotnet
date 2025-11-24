using System.ComponentModel.DataAnnotations;
using GsDotnet.API.Models;

namespace GsDotnet.API.DTOs;

public class TrainingDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TrainingType Type { get; set; }
    public TrainingFormat Format { get; set; }
    public string? Provider { get; set; }
    public decimal? Price { get; set; }
    public bool IsFree { get; set; }
    public int? DurationHours { get; set; }
    public int? SkillId { get; set; }
    public int? CareerPathId { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateTrainingDto
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    
    [MaxLength(1000)]
    public string? Description { get; set; }
    
    public TrainingType Type { get; set; }
    
    public TrainingFormat Format { get; set; }
    
    [MaxLength(200)]
    public string? Provider { get; set; }
    
    public decimal? Price { get; set; }
    
    public bool IsFree { get; set; }
    
    public int? DurationHours { get; set; }
    
    public int? SkillId { get; set; }
    
    public int? CareerPathId { get; set; }
}

public class UpdateTrainingDto
{
    [MaxLength(200)]
    public string? Title { get; set; }
    
    [MaxLength(1000)]
    public string? Description { get; set; }
    
    public TrainingType? Type { get; set; }
    
    public TrainingFormat? Format { get; set; }
    
    [MaxLength(200)]
    public string? Provider { get; set; }
    
    public decimal? Price { get; set; }
    
    public bool? IsFree { get; set; }
    
    public int? DurationHours { get; set; }
    
    public int? SkillId { get; set; }
    
    public int? CareerPathId { get; set; }
}

