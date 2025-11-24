using GsDotnet.API.Models;

namespace GsDotnet.API.DTOs;

public class CareerPredictionDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int? CareerPathId { get; set; }
    public PredictionType Type { get; set; }
    public decimal CompatibilityScore { get; set; }
    public string? Analysis { get; set; }
    public string? Recommendations { get; set; }
    public string? SkillsToDevelop { get; set; }
    public DateTime PredictedAt { get; set; }
}

public class CreateCareerPredictionDto
{
    public int UserId { get; set; }
    public int? CareerPathId { get; set; }
    public PredictionType Type { get; set; }
}

