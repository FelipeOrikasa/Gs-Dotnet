using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GsDotnet.API.Data;
using GsDotnet.API.DTOs;

namespace GsDotnet.API.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class TrainingsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<TrainingsController> _logger;

    public TrainingsController(ApplicationDbContext context, ILogger<TrainingsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResponse<TrainingDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResponse<TrainingDto>>>> GetTrainings(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] bool? isFree = null,
        [FromQuery] int? skillId = null,
        [FromQuery] int? careerPathId = null)
    {
        var query = _context.Trainings.AsQueryable();

        if (isFree.HasValue)
            query = query.Where(t => t.IsFree == isFree.Value);
        if (skillId.HasValue)
            query = query.Where(t => t.SkillId == skillId.Value);
        if (careerPathId.HasValue)
            query = query.Where(t => t.CareerPathId == careerPathId.Value);

        var totalCount = await query.CountAsync();
        var trainings = await query
            .OrderBy(t => t.Title)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var trainingDtos = trainings.Select(MapToDto);
        var pagedResponse = new PagedResponse<TrainingDto>(trainingDtos, pageNumber, pageSize, totalCount);

        return Ok(ApiResponse<PagedResponse<TrainingDto>>.SuccessResponse(pagedResponse, "Trainings retrieved successfully"));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<TrainingDto>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<TrainingDto>>> CreateTraining([FromBody] CreateTrainingDto createDto)
    {
        var training = new Models.Training
        {
            Title = createDto.Title,
            Description = createDto.Description,
            Type = createDto.Type,
            Format = createDto.Format,
            Provider = createDto.Provider,
            Price = createDto.Price,
            IsFree = createDto.IsFree,
            DurationHours = createDto.DurationHours,
            SkillId = createDto.SkillId,
            CareerPathId = createDto.CareerPathId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Trainings.Add(training);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetTraining),
            new { id = training.Id, version = "1.0" },
            ApiResponse<TrainingDto>.SuccessResponse(MapToDto(training), "Training created successfully"));
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<TrainingDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<TrainingDto>>> GetTraining(int id)
    {
        var training = await _context.Trainings.FindAsync(id);

        if (training == null)
        {
            return NotFound(ApiResponse<TrainingDto>.ErrorResponse("Training not found"));
        }

        return Ok(ApiResponse<TrainingDto>.SuccessResponse(MapToDto(training), "Training retrieved successfully"));
    }

    private static TrainingDto MapToDto(Models.Training training)
    {
        return new TrainingDto
        {
            Id = training.Id,
            Title = training.Title,
            Description = training.Description,
            Type = training.Type,
            Format = training.Format,
            Provider = training.Provider,
            Price = training.Price,
            IsFree = training.IsFree,
            DurationHours = training.DurationHours,
            SkillId = training.SkillId,
            CareerPathId = training.CareerPathId,
            CreatedAt = training.CreatedAt
        };
    }
}

