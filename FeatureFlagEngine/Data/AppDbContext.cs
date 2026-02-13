using Microsoft.EntityFrameworkCore;
using FeatureFlagEngine.Models;

namespace FeatureFlagEngine.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<FeatureFlag> Features => Set<FeatureFlag>();
        public DbSet<FlagOverride> Overrides => Set<FlagOverride>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Setup Primary Keys and Relationships
            modelBuilder.Entity<FeatureFlag>()
                .HasKey(f => f.Key);

            modelBuilder.Entity<FlagOverride>()
                .HasKey(o => o.Id);

            modelBuilder.Entity<FlagOverride>()
                .HasOne<FeatureFlag>()
                .WithMany()
                .HasForeignKey(o => o.FeatureKey)
                .OnDelete(DeleteBehavior.Cascade);
                
            // Index for Performance
            modelBuilder.Entity<FlagOverride>()
                .HasIndex(o => new { o.FeatureKey, o.Type, o.Target });
        }
    }
}