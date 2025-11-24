using Microsoft.AspNetCore.Mvc;
using GsDotnet.API.DTOs;
using GsDotnet.API.Services;

namespace GsDotnet.API.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class CareerPredictionsController : ControllerBase
{
    private readonly ICareerPredictionService _predictionService;
    private readonly ILogger<CareerPredictionsController> _logger;

    public CareerPredictionsController(
        ICareerPredictionService predictionService,
        ILogger<CareerPredictionsController> logger)
    {
        _predictionService = predictionService;
        _logger = logger;
    }

    [HttpPost("generate")]
    [ProducesResponseType(typeof(ApiResponse<CareerPredictionDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<CareerPredictionDto>>> GeneratePrediction([FromBody] CreateCareerPredictionDto createDto)
    {
        try
        {
            var prediction = await _predictionService.GeneratePredictionAsync(createDto);

            var links = new List<LinkDto>
            {
                new() { Href = $"/api/v1/career-predictions/{prediction.Id}", Rel = "self", Method = "GET" },
                new() { Href = $"/api/v1/career-predictions/user/{prediction.UserId}", Rel = "user-predictions", Method = "GET" }
            };

            return CreatedAtAction(
                nameof(GetPrediction),
                new { id = prediction.Id, version = "1.0" },
                ApiResponse<CareerPredictionDto>.SuccessResponse(prediction, "Prediction generated successfully", links));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResponse<CareerPredictionDto>.ErrorResponse(ex.Message));
        }
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<CareerPredictionDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<CareerPredictionDto>>> GetPrediction(int id)
    {
        var prediction = await _predictionService.GetPredictionByIdAsync(id);

        if (prediction == null)
        {
            return NotFound(ApiResponse<CareerPredictionDto>.ErrorResponse("Prediction not found"));
        }

        var links = new List<LinkDto>
        {
            new() { Href = $"/api/v1/career-predictions/{id}", Rel = "self", Method = "GET" },
            new() { Href = $"/api/v1/career-predictions/user/{prediction.UserId}", Rel = "user-predictions", Method = "GET" }
        };

        return Ok(ApiResponse<CareerPredictionDto>.SuccessResponse(prediction, "Prediction retrieved successfully", links));
    }

    [HttpGet("user/{userId}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CareerPredictionDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<CareerPredictionDto>>>> GetUserPredictions(int userId)
    {
        var predictions = await _predictionService.GetPredictionsByUserIdAsync(userId);

        var links = new List<LinkDto>
        {
            new() { Href = $"/api/v1/career-predictions/user/{userId}", Rel = "self", Method = "GET" },
            new() { Href = "/api/v1/career-predictions/generate", Rel = "generate", Method = "POST" }
        };

        return Ok(ApiResponse<IEnumerable<CareerPredictionDto>>.SuccessResponse(predictions, "Predictions retrieved successfully", links));
    }
}

