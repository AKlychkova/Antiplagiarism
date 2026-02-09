using FileStoring.Entities;
using JetBrains.Annotations;

namespace FileStoring.Tests.Entities;

[TestSubject(typeof(FileMetadata))]
public class FileMetadataTest
{

    [Fact]
    public void Ctor_WithValidTxtFileName_CreatesMetadata()
    {
        // Arrange
        var id = Guid.Parse("feedface-dead-beef-cafe-babecafebabe");
        var name = "document.txt";
        var location = new StoragePath("root", name);

        // Act
        var metadata = new FileMetadata(id, name, location);

        // Assert
        Assert.Equal(id, metadata.Id);
        Assert.Equal(name, metadata.Name);
        Assert.Equal(location, metadata.Location);
    }

    [Theory]
    [InlineData("document.pdf")]
    [InlineData("image.png")]
    [InlineData("file")]
    [InlineData("document.txt.backup")]
    public void Ctor_WithInvalidFileName_ThrowsArgumentException(string invalidName)
    {
        // Arrange
        var location = new StoragePath("root", invalidName);

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            new FileMetadata(Guid.NewGuid(), invalidName, location)
        );
    }

    [Fact]
    public void Ctor_WithoutId_SetsGuidEmpty()
    {
        // Arrange
        var name = "file.txt";
        var location = new StoragePath("root", name);

        // Act
        var metadata = new FileMetadata(name, location);

        // Assert
        Assert.Equal(Guid.Empty, metadata.Id);
        Assert.Equal(name, metadata.Name);
        Assert.Equal(location, metadata.Location);
    }
}