using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<CloudResource> CloudResources { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CloudResource>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ResourceName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Region).IsRequired().HasMaxLength(100);
            entity.Property(e => e.BaseHourlyRate).HasPrecision(18, 2);

            entity.HasDiscriminator<string>("ResourceType")
                .HasValue<VirtualMachine>("VirtualMachine")
                .HasValue<ManagedDatabase>("ManagedDatabase");

            entity.Property("ResourceType").HasMaxLength(50);
        });

        modelBuilder.Entity<VirtualMachine>(entity =>
        {
            entity.Property(e => e.CpuCores).IsRequired();
            entity.Property(e => e.RamMemoryGb).IsRequired();
        });

        modelBuilder.Entity<ManagedDatabase>(entity =>
        {
            entity.Property(e => e.DatabaseEngine).IsRequired().HasMaxLength(100);
            entity.Property(e => e.StorageCapacityGb).IsRequired();
        });
    }
}