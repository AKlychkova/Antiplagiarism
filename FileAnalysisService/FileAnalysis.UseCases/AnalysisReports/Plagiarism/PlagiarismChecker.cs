using FileAnalysis.Entities;
using FileAnalysis.UseCases.Hashes;

namespace FileAnalysis.UseCases.AnalysisReports.Plagiarism;

public class PlagiarismChecker(
    IHashService hashService,
    IAnalysisReportRepository reportRepository) : IPlagiarismChecker
{
    public async Task<bool> CheckAsync(Hash fileHash)
    {
        AnalysisReport? existed = await reportRepository.GetByFileHashAsync(fileHash);
        return existed != null;
    }
}