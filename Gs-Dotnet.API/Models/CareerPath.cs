using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GsDotnet.API.Models;

public class CareerPath
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    
    [MaxLength(1000)]
    public string? Description { get; set; }
    
    public CareerType Type { get; set; }
    
    public int? EstimatedYears { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal? AverageSalary { get; set; }
    
    public int? JobGrowth { get; set; } // Percentage
    
    public bool FutureCareer { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? UpdatedAt { get; set; }
}

public enum CareerType
{
    AI_Specialist,
    DataScientist,
    CloudArchitect,
    CybersecurityExpert,
    DevOpsEngineer,
    ProductManager,
    UX_Designer,
    DigitalMarketer,
    Other
}

