using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GsDotnet.API.Models;

public class Training
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    
    [MaxLength(1000)]
    public string? Description { get; set; }
    
    public TrainingType Type { get; set; }
    
    public TrainingFormat Format { get; set; }
    
    [MaxLength(200)]
    public string? Provider { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal? Price { get; set; }
    
    public bool IsFree { get; set; }
    
    public int? DurationHours { get; set; }
    
    public int? SkillId { get; set; }
    
    public int? CareerPathId { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation properties
    public virtual Skill? Skill { get; set; }
    public virtual CareerPath? CareerPath { get; set; }
}

public enum TrainingType
{
    Upskilling,
    Reskilling,
    Certification,
    Workshop,
    Course,
    Bootcamp
}

public enum TrainingFormat
{
    Online,
    InPerson,
    Hybrid,
    SelfPaced
}

