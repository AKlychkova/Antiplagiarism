using System.Text;
using FileStoring.Entities;
using FileStoring.UseCases.Files;
using FileStoring.UseCases.Files.Upload;
using JetBrains.Annotations;
using NSubstitute;

namespace FileStoring.Tests.UseCases;

[TestSubject(typeof(UploadFileUseCase))]
public class UploadFileUseCaseTest
{
    private readonly IFileMetadataRepository _metadataRepository = Substitute.For<IFileMetadataRepository>();
    private readonly ILocalStorageService _storageService = Substitute.For<ILocalStorageService>();

    private UploadFileUseCase CreateUseCase() => new(_metadataRepository, _storageService);

    [Fact]
    public async Task InvokeAsync_SavesFileAndMetadata_ReturnsId()
    {
        // Arrange
        var fileName = "test.txt";
        var expectedId = Guid.Parse("feedface-dead-beef-cafe-babecafebabe");
        var content = new MemoryStream("hello world"u8.ToArray());
        StoragePath? path = null;
        _metadataRepository
            .AddAsync(Arg.Any<FileMetadata>())
            .Returns(ci =>
            {
                var original = ci.Arg<FileMetadata>();
                return new FileMetadata(expectedId, original.Name, original.Location);
            });
        _storageService
            .SaveFileAsync(Arg.Any<StoragePath>(), Arg.Any<Stream>())
            .Returns(Task.CompletedTask)
            .AndDoes(ci => path = ci.Arg<StoragePath>());

        var useCase = CreateUseCase();

        // Act
        var resultId = await useCase.InvokeAsync(fileName, content);

        // Assert
        Assert.Equal(expectedId, resultId);
        await _storageService.Received(1).SaveFileAsync(
            Arg.Any<StoragePath>(),
            Arg.Is<Stream>(s => s == content && s.Position == 0)
        );
        await _metadataRepository.Received(1).AddAsync(
            Arg.Is<FileMetadata>(m => m.Name == fileName && m.Location == path)
        );
    }
}