using FileAnalysis.Entities;
using FileAnalysis.Infrastructure.Database;
using FileAnalysis.Infrastructure.Mappings;
using FileAnalysis.UseCases.AnalysisReports;
using Microsoft.EntityFrameworkCore;

namespace FileAnalysis.Infrastructure.Repositories;

public class AnalysisReportRepository: IAnalysisReportRepository
{
    private readonly AppDbContext _dbContext;

    public AnalysisReportRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task<AnalysisReport?> GetByFileIdAsync(Guid fileId)
    {
        var entity = await _dbContext.AnalysisReports
            .FirstOrDefaultAsync(x => x.FileId == fileId);

        return entity?.ToDomain();
    }

    public async Task<AnalysisReport?> GetByFileHashAsync(Hash fileHash)
    {
        var entity = await _dbContext.AnalysisReports
            .FirstOrDefaultAsync(x => x.FileHash == fileHash.Value);

        return entity?.ToDomain();
    }

    public async Task AddAsync(AnalysisReport analysisReport)
    {
        await _dbContext.AnalysisReports.AddAsync(analysisReport.ToEntity());
        await _dbContext.SaveChangesAsync();
    }
}