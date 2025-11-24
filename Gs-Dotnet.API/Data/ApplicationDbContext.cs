using Microsoft.EntityFrameworkCore;
using GsDotnet.API.Models;

namespace GsDotnet.API.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Skill> Skills { get; set; }
    public DbSet<CareerPath> CareerPaths { get; set; }
    public DbSet<Training> Trainings { get; set; }
    public DbSet<Wellbeing> WellbeingRecords { get; set; }
    public DbSet<CareerPrediction> CareerPredictions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
        });

        // Skill configuration
        modelBuilder.Entity<Skill>(entity =>
        {
            entity.HasIndex(e => e.Name);
        });

        // Training configuration
        modelBuilder.Entity<Training>(entity =>
        {
            entity.HasOne(t => t.Skill)
                .WithMany()
                .HasForeignKey(t => t.SkillId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(t => t.CareerPath)
                .WithMany()
                .HasForeignKey(t => t.CareerPathId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Wellbeing configuration
        modelBuilder.Entity<Wellbeing>(entity =>
        {
            entity.HasOne(w => w.User)
                .WithMany(u => u.WellbeingRecords)
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // CareerPrediction configuration
        modelBuilder.Entity<CareerPrediction>(entity =>
        {
            entity.HasOne(cp => cp.User)
                .WithMany(u => u.CareerPredictions)
                .HasForeignKey(cp => cp.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(cp => cp.CareerPath)
                .WithMany()
                .HasForeignKey(cp => cp.CareerPathId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}

