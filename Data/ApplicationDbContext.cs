using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SkillNavigator.Models;

namespace SkillNavigator.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<CareerPath> CareerPaths { get; set; }
        public DbSet<RoadmapStep> RoadmapSteps { get; set; }
        public DbSet<UserProgress> UserProgress { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relationship: CareerPath -> RoadmapSteps
            modelBuilder.Entity<RoadmapStep>()
                .HasOne(r => r.CareerPath)
                .WithMany(c => c.RoadmapSteps)
                .HasForeignKey(r => r.CareerPathId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}