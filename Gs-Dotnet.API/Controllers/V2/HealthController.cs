using Microsoft.AspNetCore.Mvc;
using GsDotnet.API.DTOs;

namespace GsDotnet.API.Controllers.V2;

[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class HealthController : ControllerBase
{
    private readonly ILogger<HealthController> _logger;

    public HealthController(ILogger<HealthController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Obtém informações detalhadas sobre a saúde da aplicação (v2)
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public ActionResult<ApiResponse<object>> GetHealth()
    {
        var healthInfo = new
        {
            status = "healthy",
            version = "2.0",
            timestamp = DateTime.UtcNow,
            uptime = Environment.TickCount / 1000.0, // segundos
            environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development",
            machineName = Environment.MachineName,
            osVersion = Environment.OSVersion.ToString(),
            dotnetVersion = Environment.Version.ToString()
        };

        var links = new List<LinkDto>
        {
            new() { Href = "/api/v2/health", Rel = "self", Method = "GET" },
            new() { Href = "/health", Rel = "health-v1", Method = "GET" },
            new() { Href = "/health/ready", Rel = "health-ready", Method = "GET" }
        };

        return Ok(ApiResponse<object>.SuccessResponse(healthInfo, "Health check v2 - Application is running", links));
    }

    /// <summary>
    /// Obtém estatísticas da aplicação (v2)
    /// </summary>
    [HttpGet("stats")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public ActionResult<ApiResponse<object>> GetStats()
    {
        var stats = new
        {
            version = "2.0",
            timestamp = DateTime.UtcNow,
            memory = new
            {
                workingSet = GC.GetTotalMemory(false) / 1024.0 / 1024.0, // MB
                gen0Collections = GC.CollectionCount(0),
                gen1Collections = GC.CollectionCount(1),
                gen2Collections = GC.CollectionCount(2)
            },
            threads = new
            {
                threadCount = System.Diagnostics.Process.GetCurrentProcess().Threads.Count,
                processorCount = Environment.ProcessorCount
            }
        };

        var links = new List<LinkDto>
        {
            new() { Href = "/api/v2/health/stats", Rel = "self", Method = "GET" },
            new() { Href = "/api/v2/health", Rel = "health", Method = "GET" }
        };

        return Ok(ApiResponse<object>.SuccessResponse(stats, "Application statistics retrieved successfully", links));
    }
}

