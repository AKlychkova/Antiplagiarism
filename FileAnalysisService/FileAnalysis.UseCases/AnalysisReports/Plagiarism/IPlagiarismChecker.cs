using FileAnalysis.Entities;

namespace FileAnalysis.UseCases.AnalysisReports.Plagiarism;

public interface IPlagiarismChecker
{
    Task<bool> CheckAsync(Hash fileHash);
}