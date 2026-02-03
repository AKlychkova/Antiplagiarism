using FileAnalysis.Entities;
using FileAnalysis.Infrastructure.Database;

namespace FileAnalysis.Infrastructure.Mappings;

public static class WordCloudMappings
{
    public static WordCloud ToDomain(this WordCloudEntity cloudEntity) => new(
        fileId: cloudEntity.FileId,
        location: new StoragePath(cloudEntity.Location)
    );

    public static WordCloudEntity ToEntity(this WordCloud cloud) => new WordCloudEntity
    {
        FileId = cloud.FileId,
        Location = cloud.Location.Segments.ToList()
    };
}