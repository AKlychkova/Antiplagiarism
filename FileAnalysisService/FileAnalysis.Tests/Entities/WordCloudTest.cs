using FileAnalysis.Entities;
using JetBrains.Annotations;

namespace FileAnalysis.Tests.Entities;

[TestSubject(typeof(WordCloud))]
public class WordCloudTest
{
    [Fact]
    public void Ctor_EmptyFileId_ThrowsArgumentException()
    {
        // Arrange
        var fileId = Guid.Empty;
        var location = new StoragePath("path");

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new WordCloud(fileId, location)
        );
    }
}