using Microsoft.EntityFrameworkCore;

namespace FileAnalysis.Infrastructure.Database;

public class AppDbContext : DbContext
{
    public DbSet<AnalysisReportEntity> AnalysisReports { get; set; }
    public DbSet<WordCloudEntity> WordClouds { get; set; }
    
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
    
}