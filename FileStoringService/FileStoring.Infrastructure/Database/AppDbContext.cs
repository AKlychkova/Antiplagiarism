using Microsoft.EntityFrameworkCore;

namespace FileStoring.Infrastructure.Database;

public sealed class AppDbContext : DbContext
{
    public DbSet<FileMetadataEntity> Files { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<FileMetadataEntity>()
            .HasIndex(e => e.Hash)
            .IsUnique();
    }
}