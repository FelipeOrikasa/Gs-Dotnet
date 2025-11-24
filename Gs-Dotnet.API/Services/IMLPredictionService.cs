using GsDotnet.API.DTOs;
using GsDotnet.API.Models;

namespace GsDotnet.API.Services;

public interface IMLPredictionService
{
    Task<MLPredictionResult> PredictCareerCompatibilityAsync(
        User user,
        CareerPath? careerPath,
        PredictionType predictionType);
}

public class MLPredictionResult
{
    public decimal CompatibilityScore { get; set; }
    public string? Analysis { get; set; }
    public string? Recommendations { get; set; }
    public string? SkillsToDevelop { get; set; }
}

