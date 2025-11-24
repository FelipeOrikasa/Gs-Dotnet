using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using GsDotnet.API.Data;
using GsDotnet.API.Models;
using GsDotnet.API.Services;

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/workfuture-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

// Use Serilog
builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddControllers();

// API Versioning
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new Microsoft.AspNetCore.Mvc.ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
});

builder.Services.AddVersionedApiExplorer(setup =>
{
    setup.GroupNameFormat = "'v'VVV";
    setup.SubstituteApiVersionInUrl = true;
});

// Entity Framework
var useSqlite = builder.Configuration.GetValue<bool>("UseSqlite", true);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? (useSqlite 
        ? builder.Configuration.GetConnectionString("SqliteConnection") ?? "Data Source=workfuture.db"
        : builder.Configuration.GetConnectionString("SqlServerConnection") ?? "Server=(localdb)\\mssqllocaldb;Database=WorkFuturePlatform;Trusted_Connection=True;MultipleActiveResultSets=true");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    if (useSqlite)
    {
        options.UseSqlite(connectionString);
    }
    else
    {
        options.UseSqlServer(connectionString);
    }
});

// Health Checks
builder.Services.AddHealthChecks()
    .AddCheck<DatabaseHealthCheck>("database", tags: new[] { "ready" })
    .AddCheck("application", () => HealthCheckResult.Healthy("Application is running"));

// JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"] ?? "YourSuperSecretKeyThatIsAtLeast32CharactersLong!";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "WorkFuturePlatform";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "WorkFuturePlatform";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
});

builder.Services.AddAuthorization();

// Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICareerPredictionService, CareerPredictionService>();
builder.Services.AddScoped<IMLPredictionService, MLPredictionService>();

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Work Future Platform API",
        Version = "v1",
        Description = "API RESTful para o Futuro do Trabalho - Desenvolvimento Profissional Inteligente",
        Contact = new OpenApiContact
        {
            Name = "Work Future Platform",
            Email = "support@workfuture.com"
        }
    });

    c.SwaggerDoc("v2", new OpenApiInfo
    {
        Title = "Work Future Platform API",
        Version = "v2",
        Description = "API RESTful v2 para o Futuro do Trabalho - Versão aprimorada com novos endpoints",
        Contact = new OpenApiContact
        {
            Name = "Work Future Platform",
            Email = "support@workfuture.com"
        }
    });

    // JWT Authentication in Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Work Future Platform API v1");
        c.SwaggerEndpoint("/swagger/v2/swagger.json", "Work Future Platform API v2");
    });
}

// Serilog Request Logging
app.UseSerilogRequestLogging();

// Health Checks with detailed response
app.MapHealthChecks("/health", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        var result = System.Text.Json.JsonSerializer.Serialize(new
        {
            status = report.Status.ToString(),
            checks = report.Entries.Select(e => new
            {
                name = e.Key,
                status = e.Value.Status.ToString(),
                description = e.Value.Description,
                duration = e.Value.Duration.TotalMilliseconds,
                exception = e.Value.Exception?.Message
            }),
            totalDuration = report.TotalDuration.TotalMilliseconds
        });
        await context.Response.WriteAsync(result);
    }
});

app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready"),
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        var result = System.Text.Json.JsonSerializer.Serialize(new
        {
            status = report.Status.ToString(),
            checks = report.Entries.Select(e => new
            {
                name = e.Key,
                status = e.Value.Status.ToString(),
                description = e.Value.Description,
                duration = e.Value.Duration.TotalMilliseconds,
                exception = e.Value.Exception?.Message
            }),
            totalDuration = report.TotalDuration.TotalMilliseconds
        });
        await context.Response.WriteAsync(result);
    }
});

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Database Migration
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var canConnect = await context.Database.CanConnectAsync();
        
        if (!canConnect)
        {
            Log.Warning("Database connection failed. Attempting to create database...");
        }
        
        await context.Database.EnsureCreatedAsync();
        Log.Information("Database initialized successfully");
        
        // Seed initial data
        await SeedDataAsync(context);
        Log.Information("Database seeded successfully");
    }
    catch (Exception ex)
    {
        Log.Warning(ex, "An error occurred while migrating or seeding the database. The application will continue to run, but database features may not work.");
        Log.Warning("If using SQL Server, make sure SQL Server LocalDB is installed, or set 'UseSqlite: true' in appsettings.json to use SQLite instead.");
    }
}

app.Run();

// Seed Data
static async Task SeedDataAsync(ApplicationDbContext context)
{
    if (context.Users.Any())
        return;

    // Create default admin user
    using var sha256 = System.Security.Cryptography.SHA256.Create();
    var passwordBytes = Encoding.UTF8.GetBytes("admin123");
    var hashBytes = sha256.ComputeHash(passwordBytes);
    var passwordHash = Convert.ToBase64String(hashBytes);

    var adminUser = new User
    {
        Username = "admin",
        Email = "admin@workfuture.com",
        PasswordHash = passwordHash,
        FullName = "Administrator",
        Role = UserRole.Admin,
        CreatedAt = DateTime.UtcNow
    };

    context.Users.Add(adminUser);
    await context.SaveChangesAsync();
}

