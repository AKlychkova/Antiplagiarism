namespace FileAnalysis.Entities;

public class WordCloud
{
    public Guid FileId { get; }
    public string Location { get; }

    public WordCloud(Guid fileId, string location)
    {
        FileId = fileId;
        Location = location;
    }
}