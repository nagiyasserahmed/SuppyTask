using Microsoft.EntityFrameworkCore;
using Suppy.Core.Data.Entities;

namespace Suppy.Core.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        public DbSet<ProcessedBatch> ProcessedBatches { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                // Indexing for faster lookups during updates
                entity.HasIndex(e => new { e.TenantId, e.ItemId }).IsUnique();
                
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
            });

            // Configure ProcessedBatch table for Idempotency
            modelBuilder.Entity<ProcessedBatch>(entity =>
            {
                entity.HasKey(e => e.BatchId);
                entity.Property(e => e.ProcessedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });
        }
    }
}