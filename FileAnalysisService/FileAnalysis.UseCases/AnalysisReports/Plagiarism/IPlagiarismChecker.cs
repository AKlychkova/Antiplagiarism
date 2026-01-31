namespace FileAnalysis.UseCases.AnalysisReports.Plagiarism;

public interface IPlagiarismChecker
{
    Task<bool> CheckAsync(string fileHash);
}