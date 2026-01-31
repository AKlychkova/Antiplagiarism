using FileAnalysis.UseCases.DTOs;

namespace FileAnalysis.UseCases.AnalysisReports.GetAnalysisReport;

public interface IGetAnalysisReportUseCase
{
    public Task<ReportDto> InvokeAsync(Guid fileId);
}