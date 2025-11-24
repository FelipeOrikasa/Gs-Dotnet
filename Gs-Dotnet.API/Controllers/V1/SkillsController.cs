using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GsDotnet.API.Data;
using GsDotnet.API.DTOs;
using GsDotnet.API.Models;

namespace GsDotnet.API.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class SkillsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<SkillsController> _logger;

    public SkillsController(ApplicationDbContext context, ILogger<SkillsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResponse<SkillDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResponse<SkillDto>>>> GetSkills(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] bool? inDemand = null,
        [FromQuery] bool? futureProof = null)
    {
        var query = _context.Skills.AsQueryable();

        if (inDemand.HasValue)
            query = query.Where(s => s.InDemand == inDemand.Value);

        if (futureProof.HasValue)
            query = query.Where(s => s.FutureProof == futureProof.Value);

        var totalCount = await query.CountAsync();
        var skills = await query
            .OrderBy(s => s.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var skillDtos = skills.Select(MapToDto);
        var pagedResponse = new PagedResponse<SkillDto>(skillDtos, pageNumber, pageSize, totalCount);

        var links = GeneratePaginationLinks(pageNumber, pagedResponse.TotalPages, "skills");

        return Ok(ApiResponse<PagedResponse<SkillDto>>.SuccessResponse(pagedResponse, "Skills retrieved successfully", links));
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<SkillDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<SkillDto>>> GetSkill(int id)
    {
        var skill = await _context.Skills.FindAsync(id);

        if (skill == null)
        {
            return NotFound(ApiResponse<SkillDto>.ErrorResponse("Skill not found"));
        }

        var links = new List<LinkDto>
        {
            new() { Href = $"/api/v1/skills/{id}", Rel = "self", Method = "GET" },
            new() { Href = $"/api/v1/skills/{id}", Rel = "update", Method = "PUT" },
            new() { Href = $"/api/v1/skills/{id}", Rel = "delete", Method = "DELETE" }
        };

        return Ok(ApiResponse<SkillDto>.SuccessResponse(MapToDto(skill), "Skill retrieved successfully", links));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<SkillDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<SkillDto>>> CreateSkill([FromBody] CreateSkillDto createDto)
    {
        var skill = new Skill
        {
            Name = createDto.Name,
            Description = createDto.Description,
            Category = createDto.Category,
            Level = createDto.Level,
            InDemand = createDto.InDemand,
            FutureProof = createDto.FutureProof,
            CreatedAt = DateTime.UtcNow
        };

        _context.Skills.Add(skill);
        await _context.SaveChangesAsync();

        var links = new List<LinkDto>
        {
            new() { Href = $"/api/v1/skills/{skill.Id}", Rel = "self", Method = "GET" }
        };

        return CreatedAtAction(
            nameof(GetSkill),
            new { id = skill.Id, version = "1.0" },
            ApiResponse<SkillDto>.SuccessResponse(MapToDto(skill), "Skill created successfully", links));
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponse<SkillDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<SkillDto>>> UpdateSkill(int id, [FromBody] UpdateSkillDto updateDto)
    {
        var skill = await _context.Skills.FindAsync(id);

        if (skill == null)
        {
            return NotFound(ApiResponse<SkillDto>.ErrorResponse("Skill not found"));
        }

        if (!string.IsNullOrEmpty(updateDto.Name))
            skill.Name = updateDto.Name;
        if (!string.IsNullOrEmpty(updateDto.Description))
            skill.Description = updateDto.Description;
        if (updateDto.Category.HasValue)
            skill.Category = updateDto.Category.Value;
        if (updateDto.Level.HasValue)
            skill.Level = updateDto.Level.Value;
        if (updateDto.InDemand.HasValue)
            skill.InDemand = updateDto.InDemand.Value;
        if (updateDto.FutureProof.HasValue)
            skill.FutureProof = updateDto.FutureProof.Value;

        skill.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(ApiResponse<SkillDto>.SuccessResponse(MapToDto(skill), "Skill updated successfully"));
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteSkill(int id)
    {
        var skill = await _context.Skills.FindAsync(id);

        if (skill == null)
        {
            return NotFound();
        }

        _context.Skills.Remove(skill);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static SkillDto MapToDto(Skill skill)
    {
        return new SkillDto
        {
            Id = skill.Id,
            Name = skill.Name,
            Description = skill.Description,
            Category = skill.Category,
            Level = skill.Level,
            InDemand = skill.InDemand,
            FutureProof = skill.FutureProof,
            CreatedAt = skill.CreatedAt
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

