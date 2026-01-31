using FileAnalysis.Entities;
using FileAnalysis.UseCases.Hash;

namespace FileAnalysis.UseCases.AnalysisReports.Plagiarism;

public class PlagiarismChecker(
    IHashService hashService,
    IAnalysisReportRepository reportRepository) : IPlagiarismChecker
{
    public async Task<bool> CheckAsync(string fileHash)
    {
        AnalysisReport? existed = await reportRepository.GetByFileHashAsync(fileHash);
        return existed != null;
    }
}