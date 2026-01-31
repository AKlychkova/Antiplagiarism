using FileAnalysis.Entities;

namespace FileAnalysis.UseCases.AnalysisReports.Statistics;

public interface IStatisticsCalculator
{
    Task<FileStatistics> CalculateAsync(Stream stream);
}