namespace FileAnalysis.Entities;

public class WordCloud
{
    public Guid FileId { get; }
    public StoragePath Location { get; }

    public WordCloud(Guid fileId, StoragePath location)
    {
        if (fileId == Guid.Empty)
        {
            throw new ArgumentException("FileId cannot be empty", nameof(fileId));
        }

        FileId = fileId;
        Location = location;
    }
}