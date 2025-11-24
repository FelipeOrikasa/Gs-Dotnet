using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GsDotnet.API.Data;
using GsDotnet.API.DTOs;

namespace GsDotnet.API.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class WellbeingController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<WellbeingController> _logger;

    public WellbeingController(ApplicationDbContext context, ILogger<WellbeingController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<WellbeingDto>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<WellbeingDto>>> CreateWellbeing([FromBody] CreateWellbeingDto createDto)
    {
        var wellbeing = new Models.Wellbeing
        {
            UserId = createDto.UserId,
            StressLevel = createDto.StressLevel,
            WorkLifeBalance = createDto.WorkLifeBalance,
            JobSatisfaction = createDto.JobSatisfaction,
            MentalHealthScore = createDto.MentalHealthScore,
            WorkHours = createDto.WorkHours,
            IsRemote = createDto.IsRemote,
            RecordedAt = DateTime.UtcNow
        };

        _context.WellbeingRecords.Add(wellbeing);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetWellbeing),
            new { id = wellbeing.Id, version = "1.0" },
            ApiResponse<WellbeingDto>.SuccessResponse(MapToDto(wellbeing), "Wellbeing record created successfully"));
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<WellbeingDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<WellbeingDto>>> GetWellbeing(int id)
    {
        var wellbeing = await _context.WellbeingRecords.FindAsync(id);

        if (wellbeing == null)
        {
            return NotFound(ApiResponse<WellbeingDto>.ErrorResponse("Wellbeing record not found"));
        }

        return Ok(ApiResponse<WellbeingDto>.SuccessResponse(MapToDto(wellbeing), "Wellbeing record retrieved successfully"));
    }

    [HttpGet("user/{userId}")]
    [ProducesResponseType(typeof(ApiResponse<PagedResponse<WellbeingDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResponse<WellbeingDto>>>> GetUserWellbeing(
        int userId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var query = _context.WellbeingRecords.Where(w => w.UserId == userId);

        var totalCount = await query.CountAsync();
        var records = await query
            .OrderByDescending(w => w.RecordedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var dtos = records.Select(MapToDto);
        var pagedResponse = new PagedResponse<WellbeingDto>(dtos, pageNumber, pageSize, totalCount);

        return Ok(ApiResponse<PagedResponse<WellbeingDto>>.SuccessResponse(pagedResponse, "Wellbeing records retrieved successfully"));
    }

    [HttpGet("user/{userId}/average-mental-health")]
    [ProducesResponseType(typeof(ApiResponse<decimal>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<decimal>>> GetAverageMentalHealth(int userId)
    {
        var average = await _context.WellbeingRecords
            .Where(w => w.UserId == userId)
            .AverageAsync(w => (decimal?)w.MentalHealthScore) ?? 0;

        return Ok(ApiResponse<decimal>.SuccessResponse(average, "Average mental health score retrieved successfully"));
    }

    private static WellbeingDto MapToDto(Models.Wellbeing wellbeing)
    {
        return new WellbeingDto
        {
            Id = wellbeing.Id,
            UserId = wellbeing.UserId,
            StressLevel = wellbeing.StressLevel,
            WorkLifeBalance = wellbeing.WorkLifeBalance,
            JobSatisfaction = wellbeing.JobSatisfaction,
            MentalHealthScore = wellbeing.MentalHealthScore,
            WorkHours = wellbeing.WorkHours,
            IsRemote = wellbeing.IsRemote,
            RecordedAt = wellbeing.RecordedAt
        };
    }
}

