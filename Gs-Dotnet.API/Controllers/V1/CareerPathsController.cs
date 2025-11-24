using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GsDotnet.API.Data;
using GsDotnet.API.DTOs;
using GsDotnet.API.Models;

namespace GsDotnet.API.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class CareerPathsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CareerPathsController> _logger;

    public CareerPathsController(ApplicationDbContext context, ILogger<CareerPathsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResponse<CareerPathDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResponse<CareerPathDto>>>> GetCareerPaths(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] bool? futureCareer = null)
    {
        var query = _context.CareerPaths.AsQueryable();

        if (futureCareer.HasValue)
            query = query.Where(cp => cp.FutureCareer == futureCareer.Value);

        var totalCount = await query.CountAsync();
        var careerPaths = await query
            .OrderBy(cp => cp.Title)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var careerPathDtos = careerPaths.Select(MapToDto);
        var pagedResponse = new PagedResponse<CareerPathDto>(careerPathDtos, pageNumber, pageSize, totalCount);

        var links = GeneratePaginationLinks(pageNumber, pagedResponse.TotalPages, "career-paths");

        return Ok(ApiResponse<PagedResponse<CareerPathDto>>.SuccessResponse(pagedResponse, "Career paths retrieved successfully", links));
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<CareerPathDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<CareerPathDto>>> GetCareerPath(int id)
    {
        var careerPath = await _context.CareerPaths.FindAsync(id);

        if (careerPath == null)
        {
            return NotFound(ApiResponse<CareerPathDto>.ErrorResponse("Career path not found"));
        }

        var links = new List<LinkDto>
        {
            new() { Href = $"/api/v1/career-paths/{id}", Rel = "self", Method = "GET" },
            new() { Href = $"/api/v1/career-paths/{id}", Rel = "update", Method = "PUT" },
            new() { Href = $"/api/v1/career-paths/{id}", Rel = "delete", Method = "DELETE" },
            new() { Href = $"/api/v1/trainings?careerPathId={id}", Rel = "trainings", Method = "GET" }
        };

        return Ok(ApiResponse<CareerPathDto>.SuccessResponse(MapToDto(careerPath), "Career path retrieved successfully", links));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<CareerPathDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<CareerPathDto>>> CreateCareerPath([FromBody] CreateCareerPathDto createDto)
    {
        var careerPath = new CareerPath
        {
            Title = createDto.Title,
            Description = createDto.Description,
            Type = createDto.Type,
            EstimatedYears = createDto.EstimatedYears,
            AverageSalary = createDto.AverageSalary,
            JobGrowth = createDto.JobGrowth,
            FutureCareer = createDto.FutureCareer,
            CreatedAt = DateTime.UtcNow
        };

        _context.CareerPaths.Add(careerPath);
        await _context.SaveChangesAsync();

        var links = new List<LinkDto>
        {
            new() { Href = $"/api/v1/career-paths/{careerPath.Id}", Rel = "self", Method = "GET" }
        };

        return CreatedAtAction(
            nameof(GetCareerPath),
            new { id = careerPath.Id, version = "1.0" },
            ApiResponse<CareerPathDto>.SuccessResponse(MapToDto(careerPath), "Career path created successfully", links));
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponse<CareerPathDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<CareerPathDto>>> UpdateCareerPath(int id, [FromBody] UpdateCareerPathDto updateDto)
    {
        var careerPath = await _context.CareerPaths.FindAsync(id);

        if (careerPath == null)
        {
            return NotFound(ApiResponse<CareerPathDto>.ErrorResponse("Career path not found"));
        }

        if (!string.IsNullOrEmpty(updateDto.Title))
            careerPath.Title = updateDto.Title;
        if (!string.IsNullOrEmpty(updateDto.Description))
            careerPath.Description = updateDto.Description;
        if (updateDto.Type.HasValue)
            careerPath.Type = updateDto.Type.Value;
        if (updateDto.EstimatedYears.HasValue)
            careerPath.EstimatedYears = updateDto.EstimatedYears;
        if (updateDto.AverageSalary.HasValue)
            careerPath.AverageSalary = updateDto.AverageSalary;
        if (updateDto.JobGrowth.HasValue)
            careerPath.JobGrowth = updateDto.JobGrowth;
        if (updateDto.FutureCareer.HasValue)
            careerPath.FutureCareer = updateDto.FutureCareer.Value;

        careerPath.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(ApiResponse<CareerPathDto>.SuccessResponse(MapToDto(careerPath), "Career path updated successfully"));
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteCareerPath(int id)
    {
        var careerPath = await _context.CareerPaths.FindAsync(id);

        if (careerPath == null)
        {
            return NotFound();
        }

        _context.CareerPaths.Remove(careerPath);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static CareerPathDto MapToDto(CareerPath careerPath)
    {
        return new CareerPathDto
        {
            Id = careerPath.Id,
            Title = careerPath.Title,
            Description = careerPath.Description,
            Type = careerPath.Type,
            EstimatedYears = careerPath.EstimatedYears,
            AverageSalary = careerPath.AverageSalary,
            JobGrowth = careerPath.JobGrowth,
            FutureCareer = careerPath.FutureCareer,
            CreatedAt = careerPath.CreatedAt
        };
    }

    private static List<LinkDto> GeneratePaginationLinks(int currentPage, int totalPages, string resource)
    {
        var links = new List<LinkDto>
        {
            new() { Href = $"/api/v1/{resource}?pageNumber={currentPage}", Rel = "self", Method = "GET" }
        };

        if (currentPage > 1)
        {
            links.Add(new LinkDto { Href = $"/api/v1/{resource}?pageNumber={currentPage - 1}", Rel = "prev", Method = "GET" });
        }

        if (currentPage < totalPages)
        {
            links.Add(new LinkDto { Href = $"/api/v1/{resource}?pageNumber={currentPage + 1}", Rel = "next", Method = "GET" });
        }

        return links;
    }
}

