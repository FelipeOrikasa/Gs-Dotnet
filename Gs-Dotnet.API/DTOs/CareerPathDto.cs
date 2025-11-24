using System.ComponentModel.DataAnnotations;
using GsDotnet.API.Models;

namespace GsDotnet.API.DTOs;

public class CareerPathDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public CareerType Type { get; set; }
    public int? EstimatedYears { get; set; }
    public decimal? AverageSalary { get; set; }
    public int? JobGrowth { get; set; }
    public bool FutureCareer { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateCareerPathDto
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    
    [MaxLength(1000)]
    public string? Description { get; set; }
    
    public CareerType Type { get; set; }
    
    public int? EstimatedYears { get; set; }
    
    public decimal? AverageSalary { get; set; }
    
    public int? JobGrowth { get; set; }
    
    public bool FutureCareer { get; set; }
}

public class UpdateCareerPathDto
{
    [MaxLength(200)]
    public string? Title { get; set; }
    
    [MaxLength(1000)]
    public string? Description { get; set; }
    
    public CareerType? Type { get; set; }
    
    public int? EstimatedYears { get; set; }
    
    public decimal? AverageSalary { get; set; }
    
    public int? JobGrowth { get; set; }
    
    public bool? FutureCareer { get; set; }
}

