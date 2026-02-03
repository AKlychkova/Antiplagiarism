using FileAnalysis.Entities;

namespace FileAnalysis.UseCases.AnalysisReports;

public interface IAnalysisReportRepository
{
    Task<AnalysisReport?> GetByFileIdAsync(Guid fileId);
    Task<AnalysisReport?> GetByFileHashAsync(Hash fileHash);
    Task AddAsync(AnalysisReport analysisReport);
}