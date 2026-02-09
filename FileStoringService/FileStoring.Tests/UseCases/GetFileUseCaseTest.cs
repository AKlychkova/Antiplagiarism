using System.Text;
using FileStoring.Entities;
using FileStoring.UseCases.Files;
using FileStoring.UseCases.Files.Get;
using JetBrains.Annotations;
using NSubstitute;

namespace FileStoring.Tests.UseCases;

[TestSubject(typeof(GetFileUseCase))]
public class GetFileUseCaseTest
{
    private readonly IFileMetadataRepository _metadataRepository = Substitute.For<IFileMetadataRepository>();
    private readonly ILocalStorageService _storageService = Substitute.For<ILocalStorageService>();

    private GetFileUseCase CreateUseCase() => new (_metadataRepository, _storageService);

    [Fact]
    public async Task InvokeAsync_ReturnsFileDto_WhenMetadataExists()
    {
        // Arrange
        var fileId = Guid.Parse("feedface-dead-beef-cafe-babecafebabe");
        var location = new StoragePath("root", "file.txt");
        var metadata = new FileMetadata(fileId, "file.txt", location);

        var contentStream = new MemoryStream("hello"u8.ToArray());
        contentStream.Position = 0;

        _metadataRepository
            .GetByIdAsync(fileId)
            .Returns(metadata);

        _storageService
            .GetFileStream(location)
            .Returns(contentStream);

        var useCase = CreateUseCase();

        // Act
        var result = await useCase.InvokeAsync(fileId);

        // Assert
        Assert.Equal("file.txt", result.Name);
        Assert.Equal(contentStream, result.Content);

        await _metadataRepository.Received(1).GetByIdAsync(fileId);
        _storageService.Received(1).GetFileStream(location);
    }

    [Fact]
    public async Task InvokeAsync_ThrowsFileNotFoundException_WhenMetadataDoesNotExist()
    {
        // Arrange
        var fileId = Guid.Parse("feedface-dead-beef-cafe-babecafebabe");
        _metadataRepository
            .GetByIdAsync(fileId)
            .Returns((FileMetadata?)null);

        var useCase = CreateUseCase();

        // Act & Assert
        var exception = await Assert.ThrowsAsync<FileNotFoundException>(() =>
            useCase.InvokeAsync(fileId)
        );
    }
}