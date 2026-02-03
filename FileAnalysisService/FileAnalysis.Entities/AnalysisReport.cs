namespace FileAnalysis.Entities;

public class AnalysisReport
{
    public Guid FileId { get; }
    public FileStatistics Statistics { get; }

    public bool IsPlagiarised { get; }

    public Hash FileHash { get; }

    public AnalysisReport(
        Guid fileId,
        FileStatistics statistics,
        bool isPlagiarised,
        Hash fileHash
    )
    {
        if (fileId == Guid.Empty)
        {
            throw new ArgumentException("FileId cannot be empty", nameof(fileId));
        }

        FileId = fileId;
        Statistics = statistics;
        IsPlagiarised = isPlagiarised;
        FileHash = fileHash;
    }
}