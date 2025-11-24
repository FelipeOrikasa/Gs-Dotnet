using GsDotnet.API.DTOs;

namespace GsDotnet.API.Services;

public interface ICareerPredictionService
{
    Task<CareerPredictionDto> GeneratePredictionAsync(CreateCareerPredictionDto createDto);
    Task<CareerPredictionDto?> GetPredictionByIdAsync(int id);
    Task<IEnumerable<CareerPredictionDto>> GetPredictionsByUserIdAsync(int userId);
}

