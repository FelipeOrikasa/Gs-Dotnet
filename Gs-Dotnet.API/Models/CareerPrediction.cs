using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GsDotnet.API.Models;

public class CareerPrediction
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public int UserId { get; set; }
    
    public int? CareerPathId { get; set; }
    
    public PredictionType Type { get; set; }
    
    [Column(TypeName = "decimal(5,2)")]
    public decimal CompatibilityScore { get; set; } // 0-100
    
    [MaxLength(2000)]
    public string? Analysis { get; set; }
    
    [MaxLength(1000)]
    public string? Recommendations { get; set; }
    
    [MaxLength(500)]
    public string? SkillsToDevelop { get; set; }
    
    public DateTime PredictedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual CareerPath? CareerPath { get; set; }
}

public enum PredictionType
{
    ShortTerm,  // 1-2 years
    MediumTerm, // 3-5 years
    LongTerm    // 5+ years
}

