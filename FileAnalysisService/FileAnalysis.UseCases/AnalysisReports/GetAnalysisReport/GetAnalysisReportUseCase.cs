using FileAnalysis.Entities;
using FileAnalysis.UseCases.AnalysisReports.Plagiarism;
using FileAnalysis.UseCases.AnalysisReports.Statistics;
using FileAnalysis.UseCases.DTOs;
using FileAnalysis.UseCases.Files;
using FileAnalysis.UseCases.Hashes;

namespace FileAnalysis.UseCases.AnalysisReports.GetAnalysisReport;

public class GetAnalysisReportUseCase(
    IStatisticsCalculator statisticsCalculator,
    IPlagiarismChecker plagiarismChecker,
    IFileStoringServiceConnector storingServiceConnector,
    IAnalysisReportRepository reportRepository,
    IHashService hashService) : IGetAnalysisReportUseCase
{
    public async Task<ReportDto> InvokeAsync(Guid fileId)
    {
        AnalysisReport? report = await reportRepository.GetByFileIdAsync(fileId);
        if (report != null)
        {
            return await BuildFromExistingAsync(fileId, report);
        }

        return await BuildAndSaveNewAsync(fileId);
    }
    
    private async Task<ReportDto> BuildFromExistingAsync(Guid fileId, AnalysisReport report)
    {
        string fileName = await storingServiceConnector.GetFileNameAsync(fileId);
        return MapToDto(fileName, report.Statistics, report.IsPlagiarised);
    }
    
    private async Task<ReportDto> BuildAndSaveNewAsync(Guid fileId)
    {
        using FileDto file = await storingServiceConnector.GetFileAsync(fileId);

        Hash hash = await hashService.ComputeHashAsync(file.Content);
        bool isPlagiarised = await plagiarismChecker.CheckAsync(hash);
        FileStatistics stats = await statisticsCalculator.CalculateAsync(file.Content);

        var report = new AnalysisReport(fileId, stats, isPlagiarised, hash);
        await reportRepository.AddAsync(report);

        return MapToDto(file.Name, stats, isPlagiarised);
    }
    
    private static ReportDto MapToDto(string fileName, FileStatistics stats, bool isPlagiarised)
    {
        return new ReportDto(
            FileName: fileName,
            Statistics: new StatisticsDto(
                ParagraphCount: stats.ParagraphCount,
                WordCount: stats.WordCount,
                CharacterCount: stats.CharacterCount
            ),
            IsPlagiarised: isPlagiarised
        );
    }
}