using System.ComponentModel.DataAnnotations;
using GsDotnet.API.Models;

namespace GsDotnet.API.DTOs;

public class WellbeingDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int StressLevel { get; set; }
    public int WorkLifeBalance { get; set; }
    public int JobSatisfaction { get; set; }
    public int MentalHealthScore { get; set; }
    public int? WorkHours { get; set; }
    public bool IsRemote { get; set; }
    public DateTime RecordedAt { get; set; }
}

public class CreateWellbeingDto
{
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
}

