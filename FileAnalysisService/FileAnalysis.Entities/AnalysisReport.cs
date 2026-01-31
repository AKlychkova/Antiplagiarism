namespace FileAnalysis.Entities;

public class AnalysisReport
{
    public Guid FileId { get; }
    public FileStatistics Statistics { get; }

    public bool IsPlagiarised { get; }

    public string FileHash { get; }

    public AnalysisReport(
        Guid fileId,
        FileStatistics statistics,
        bool isPlagiarised,
        string fileHash
    )
    {
        FileId = fileId;
        Statistics = statistics;
        IsPlagiarised = isPlagiarised;
        FileHash = fileHash;
    }
}