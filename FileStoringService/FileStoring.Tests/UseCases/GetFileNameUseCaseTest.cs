using FileStoring.UseCases.Files;
using FileStoring.UseCases.Files.GetName;
using JetBrains.Annotations;
using NSubstitute;

namespace FileStoring.Tests.UseCases;

[TestSubject(typeof(GetFileNameUseCase))]
public class GetFileNameUseCaseTest
{
    private readonly IFileMetadataRepository _repository = Substitute.For<IFileMetadataRepository>();

    private GetFileNameUseCase CreateUseCase() => new(_repository);

    [Fact]
    public async Task InvokeAsync_ReturnsFileName_WhenFileExists()
    {
        // Arrange
        var fileId = Guid.Parse("feedface-dead-beef-cafe-babecafebabe");
        var expectedName = "document.txt";
        _repository
            .GetNameByIdAsync(fileId)
            .Returns(expectedName);

        var useCase = CreateUseCase();

        // Act
        var result = await useCase.InvokeAsync(fileId);

        // Assert
        Assert.Equal(expectedName, result);
    }

    [Fact]
    public async Task InvokeAsync_ThrowsFileNotFoundException_WhenFileDoesNotExist()
    {
        // Arrange
        var fileId = Guid.Parse("feedface-dead-beef-cafe-babecafebabe");
        _repository
            .GetNameByIdAsync(fileId)
            .Returns((string?)null);

        var useCase = CreateUseCase();

        // Act & Assert
        await Assert.ThrowsAsync<FileNotFoundException>(() =>
            useCase.InvokeAsync(fileId)
        );
    }
}