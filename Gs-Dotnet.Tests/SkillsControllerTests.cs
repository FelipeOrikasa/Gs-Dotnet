using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using GsDotnet.API.Controllers.V1;
using GsDotnet.API.Data;
using GsDotnet.API.DTOs;
using Xunit;

namespace GsDotnet.Tests;

public class SkillsControllerTests
{
    private readonly ApplicationDbContext _context;
    private readonly SkillsController _controller;

    public SkillsControllerTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        var logger = new Mock<ILogger<SkillsController>>();
        _controller = new SkillsController(_context, logger.Object);
    }

    [Fact]
    public async Task GetSkills_ReturnsOkResult()
    {
        // Arrange
        var skill = new API.Models.Skill
        {
            Name = "C#",
            Description = "C# Programming",
            Category = API.Models.SkillCategory.Technology,
            Level = API.Models.SkillLevel.Advanced,
            InDemand = true,
            FutureProof = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Skills.Add(skill);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetSkills();

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        okResult!.Value.Should().BeOfType<ApiResponse<PagedResponse<SkillDto>>>();
    }

    [Fact]
    public async Task CreateSkill_ReturnsCreatedResult()
    {
        // Arrange
        var createDto = new CreateSkillDto
        {
            Name = "Python",
            Description = "Python Programming",
            Category = GsDotnet.API.Models.SkillCategory.Technology,
            Level = GsDotnet.API.Models.SkillLevel.Intermediate,
            InDemand = true,
            FutureProof = true
        };

        // Act
        var result = await _controller.CreateSkill(createDto);

        // Assert
        result.Result.Should().BeOfType<CreatedAtActionResult>();
    }

    [Fact]
    public async Task GetSkill_WithValidId_ReturnsOkResult()
    {
        // Arrange
        var skill = new GsDotnet.API.Models.Skill
        {
            Name = "JavaScript",
            Description = "JavaScript Programming",
            Category = GsDotnet.API.Models.SkillCategory.Technology,
            Level = GsDotnet.API.Models.SkillLevel.Advanced,
            InDemand = true,
            FutureProof = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Skills.Add(skill);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetSkill(skill.Id);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task GetSkill_WithInvalidId_ReturnsNotFound()
    {
        // Act
        var result = await _controller.GetSkill(999);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }
}

