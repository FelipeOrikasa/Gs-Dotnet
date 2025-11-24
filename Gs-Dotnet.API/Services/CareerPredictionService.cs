using Microsoft.EntityFrameworkCore;
using GsDotnet.API.Data;
using GsDotnet.API.DTOs;
using GsDotnet.API.Models;

namespace GsDotnet.API.Services;

public class CareerPredictionService : ICareerPredictionService
{
    private readonly ApplicationDbContext _context;
    private readonly IMLPredictionService _mlService;
    private readonly ILogger<CareerPredictionService> _logger;

    public CareerPredictionService(
        ApplicationDbContext context,
        IMLPredictionService mlService,
        ILogger<CareerPredictionService> logger)
    {
        _context = context;
        _mlService = mlService;
        _logger = logger;
    }

    public async Task<CareerPredictionDto> GeneratePredictionAsync(CreateCareerPredictionDto createDto)
    {
        var user = await _context.Users
            .Include(u => u.WellbeingRecords)
            .FirstOrDefaultAsync(u => u.Id == createDto.UserId);

        if (user == null)
        {
            throw new ArgumentException("User not found", nameof(createDto.UserId));
        }

        CareerPath? careerPath = null;
        if (createDto.CareerPathId.HasValue)
        {
            careerPath = await _context.CareerPaths
                .FirstOrDefaultAsync(cp => cp.Id == createDto.CareerPathId.Value);
        }

        // Use ML.NET to generate prediction
        var prediction = await _mlService.PredictCareerCompatibilityAsync(user, careerPath, createDto.Type);

        var careerPrediction = new CareerPrediction
        {
            UserId = createDto.UserId,
            CareerPathId = createDto.CareerPathId,
            Type = createDto.Type,
            CompatibilityScore = prediction.CompatibilityScore,
            Analysis = prediction.Analysis,
            Recommendations = prediction.Recommendations,
            SkillsToDevelop = prediction.SkillsToDevelop,
            PredictedAt = DateTime.UtcNow
        };

        _context.CareerPredictions.Add(careerPrediction);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Career prediction generated for user {UserId}", createDto.UserId);

        return MapToDto(careerPrediction);
    }

    public async Task<CareerPredictionDto?> GetPredictionByIdAsync(int id)
    {
        var prediction = await _context.CareerPredictions
            .FirstOrDefaultAsync(cp => cp.Id == id);

        return prediction == null ? null : MapToDto(prediction);
    }

    public async Task<IEnumerable<CareerPredictionDto>> GetPredictionsByUserIdAsync(int userId)
    {
        var predictions = await _context.CareerPredictions
            .Where(cp => cp.UserId == userId)
            .OrderByDescending(cp => cp.PredictedAt)
            .ToListAsync();

        return predictions.Select(MapToDto);
    }

    private static CareerPredictionDto MapToDto(CareerPrediction prediction)
    {
        return new CareerPredictionDto
        {
            Id = prediction.Id,
            UserId = prediction.UserId,
            CareerPathId = prediction.CareerPathId,
            Type = prediction.Type,
            CompatibilityScore = prediction.CompatibilityScore,
            Analysis = prediction.Analysis,
            Recommendations = prediction.Recommendations,
            SkillsToDevelop = prediction.SkillsToDevelop,
            PredictedAt = prediction.PredictedAt
        };
    }
}

