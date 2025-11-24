using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GsDotnet.API.Models;

public class Wellbeing
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public int UserId { get; set; }
    
    [Range(1, 10)]
    public int StressLevel { get; set; }
    
    [Range(1, 10)]
    public int WorkLifeBalance { get; set; }
    
    [Range(1, 10)]
    public int JobSatisfaction { get; set; }
    
    [Range(1, 10)]
    public int MentalHealthScore { get; set; }
    
    public int? WorkHours { get; set; }
    
    public bool IsRemote { get; set; }
    
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation property
    public virtual User User { get; set; } = null!;
}

