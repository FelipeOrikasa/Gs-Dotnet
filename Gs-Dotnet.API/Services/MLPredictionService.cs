using Microsoft.ML;
using Microsoft.ML.Data;
using GsDotnet.API.DTOs;
using GsDotnet.API.Models;

namespace GsDotnet.API.Services;

public class MLPredictionService : IMLPredictionService
{
    private readonly ILogger<MLPredictionService> _logger;
    private MLContext? _mlContext;

    public MLPredictionService(ILogger<MLPredictionService> logger)
    {
        _logger = logger;
        _mlContext = new MLContext(seed: 0);
    }

    public async Task<MLPredictionResult> PredictCareerCompatibilityAsync(
        User user,
        CareerPath? careerPath,
        PredictionType predictionType)
    {
        // Simulate ML prediction (in a real scenario, you would train a model)
        await Task.Delay(100); // Simulate async processing

        // Calculate compatibility score based on user profile
        var score = CalculateCompatibilityScore(user, careerPath, predictionType);
        
        var analysis = GenerateAnalysis(user, careerPath, score);
        var recommendations = GenerateRecommendations(user, careerPath, score);
        var skillsToDevelop = GenerateSkillsToDevelop(user, careerPath);

        _logger.LogInformation("ML prediction generated for user {UserId} with score {Score}", user.Id, score);

        return new MLPredictionResult
        {
            CompatibilityScore = score,
            Analysis = analysis,
            Recommendations = recommendations,
            SkillsToDevelop = skillsToDevelop
        };
    }

    private static decimal CalculateCompatibilityScore(User user, CareerPath? careerPath, PredictionType type)
    {
        // Base score
        var score = 50m;

        // Adjust based on years of experience
        if (user.YearsOfExperience.HasValue)
        {
            score += Math.Min(user.YearsOfExperience.Value * 2, 20);
        }

        // Adjust based on wellbeing
        var avgWellbeing = user.WellbeingRecords.Any() 
            ? user.WellbeingRecords.Average(w => (w.MentalHealthScore + w.JobSatisfaction) / 2m)
            : 5m;
        score += (avgWellbeing - 5) * 2;

        // Adjust based on prediction type
        score += type switch
        {
            PredictionType.ShortTerm => 10,
            PredictionType.MediumTerm => 5,
            PredictionType.LongTerm => 0,
            _ => 0
        };

        // Random variation to simulate ML prediction
        var random = new Random();
        score += (decimal)(random.NextDouble() * 20 - 10);

        return Math.Max(0, Math.Min(100, score));
    }

    private static string GenerateAnalysis(User user, CareerPath? careerPath, decimal score)
    {
        var analysis = $"Análise de compatibilidade para {user.Username}";
        
        if (careerPath != null)
        {
            analysis += $" com a carreira de {careerPath.Title}";
        }
        
        analysis += $".\n\nScore de compatibilidade: {score:F2}/100.\n\n";
        
        if (score >= 80)
        {
            analysis += "Excelente compatibilidade! Você possui um perfil muito alinhado com esta carreira.";
        }
        else if (score >= 60)
        {
            analysis += "Boa compatibilidade. Com desenvolvimento de algumas habilidades, você pode ter sucesso nesta carreira.";
        }
        else
        {
            analysis += "Compatibilidade moderada. Será necessário investir em desenvolvimento de habilidades e experiência.";
        }

        if (user.YearsOfExperience.HasValue)
        {
            analysis += $"\n\nSua experiência de {user.YearsOfExperience} anos é um diferencial importante.";
        }

        return analysis;
    }

    private static string GenerateRecommendations(User user, CareerPath? careerPath, decimal score)
    {
        var recommendations = "Recomendações:\n\n";
        
        if (score < 70)
        {
            recommendations += "1. Invista em cursos e certificações relevantes\n";
            recommendations += "2. Busque oportunidades de projetos práticos\n";
            recommendations += "3. Conecte-se com profissionais da área\n";
        }
        else
        {
            recommendations += "1. Continue desenvolvendo suas habilidades técnicas\n";
            recommendations += "2. Participe de comunidades e eventos da área\n";
            recommendations += "3. Considere buscar certificações avançadas\n";
        }

        if (careerPath != null && careerPath.FutureCareer)
        {
            recommendations += "4. Esta é uma carreira do futuro - excelente escolha!\n";
        }

        return recommendations;
    }

    private static string GenerateSkillsToDevelop(User user, CareerPath? careerPath)
    {
        var skills = new List<string>();

        if (careerPath != null)
        {
            skills.AddRange(careerPath.Type switch
            {
                CareerType.AI_Specialist => new[] { "Machine Learning", "Python", "TensorFlow", "Deep Learning" },
                CareerType.DataScientist => new[] { "Python", "R", "SQL", "Data Visualization", "Statistics" },
                CareerType.CloudArchitect => new[] { "AWS", "Azure", "Docker", "Kubernetes", "DevOps" },
                CareerType.CybersecurityExpert => new[] { "Network Security", "Ethical Hacking", "Risk Assessment", "Compliance" },
                _ => new[] { "Habilidades técnicas específicas", "Soft skills", "Liderança" }
            });
        }
        else
        {
            skills.AddRange(new[] { "Habilidades técnicas", "Soft skills", "Comunicação", "Trabalho em equipe" });
        }

        return string.Join(", ", skills);
    }
}

