using FileAnalysis.Entities;
using FileAnalysis.Infrastructure.Database;

namespace FileAnalysis.Infrastructure.Mappings;

public static class AnalysisReportMappings
{
    public static AnalysisReport ToDomain(this AnalysisReportEntity reportEntity) => new(
        fileId: reportEntity.FileId,
        statistics: new FileStatistics(
            ParagraphCount: reportEntity.ParagraphCount,
            WordCount: reportEntity.WordCount,
            CharacterCount: reportEntity.CharacterCount
        ),
        isPlagiarised: reportEntity.IsPlagiarised,
        fileHash: new Hash(reportEntity.FileHash)
    );

    public static AnalysisReportEntity ToEntity(this AnalysisReport report) => new AnalysisReportEntity
    {
        FileId = report.FileId,
        CharacterCount = report.Statistics.CharacterCount,
        WordCount = report.Statistics.WordCount,
        ParagraphCount = report.Statistics.ParagraphCount,
        IsPlagiarised = report.IsPlagiarised,
        FileHash = (string)report.FileHash
    };
}