using System.Text;
using FileAnalysis.Entities;
using FileAnalysis.UseCases.DTOs;
using FileAnalysis.UseCases.Files;
using FileAnalysis.UseCases.WordClouds;
using FileAnalysis.UseCases.WordClouds.Get;
using FileStoring.UseCases.Files;
using JetBrains.Annotations;
using NSubstitute;

namespace FileAnalysis.Tests.UseCases;

[TestSubject(typeof(GetWordCloudUseCase))]
public class GetWordCloudUseCaseTest
{
    private readonly IWordCloudRepository _repository = Substitute.For<IWordCloudRepository>();
    private readonly ILocalStorageService _storageService = Substitute.For<ILocalStorageService>();
    private readonly IWordCloudApiConnector _wordCloudConnector = Substitute.For<IWordCloudApiConnector>();
    private readonly IFileStoringServiceConnector _fileStoringConnector = Substitute.For<IFileStoringServiceConnector>();

    private GetWordCloudUseCase CreateUseCase()
        => new GetWordCloudUseCase(
            repository: _repository,
            storageService: _storageService,
            wordCloudConnector: _wordCloudConnector,
            fileStoringConnector: _fileStoringConnector
        );
    
    [Fact]
    public async Task InvokeAsync_WhenItExists_ReturnsExistingWordCloud()
    {
        // Arrange
        var fileId = Guid.Parse("deadbeef-dead-beef-dead-beefdeadbeef");
        var location = new StoragePath("WordClouds", "image.png");
        var existingCloud = new WordCloud(fileId, location);
        _repository.GetByFileIdAsync(fileId).Returns(existingCloud);

        var memoryStream = new MemoryStream("existing cloud"u8.ToArray());
        _storageService.GetFileStream(location).Returns(memoryStream);

        var useCase = CreateUseCase();

        // Act
        var result = await useCase.InvokeAsync(fileId);

        // Assert
        Assert.Equal(memoryStream, result);
        Assert.Equal(0, result.Position);
        await _repository.DidNotReceive().AddAsync(Arg.Any<WordCloud>());
    }

    [Fact]
    public async Task InvokeAsync_WhenItDoesNotExist_CreatesAndSavesNewWordCloud()
    {
        // Arrange
        var fileId = Guid.Parse("deadbeef-dead-beef-dead-beefdeadbeef");
        
        _repository.GetByFileIdAsync(fileId).Returns(Task.FromResult<WordCloud?>(null));

        var fileContent = new MemoryStream("file content"u8.ToArray());
        var fileDto = new FileDto("test_file.txt", fileContent);
        _fileStoringConnector.GetFileAsync(fileId).Returns(fileDto);

        var generatedStream = new MemoryStream("word cloud"u8.ToArray());
        _wordCloudConnector.GenerateWordCloudAsync(fileContent).Returns(generatedStream);

        var useCase = CreateUseCase();

        // Act
        var result = await useCase.InvokeAsync(fileId);

        // Assert
        Assert.Equal(generatedStream, result);
        Assert.Equal(0, result.Position);
        
        await _storageService.Received(1).SaveFileAsync(
            Arg.Any<StoragePath>(),
            Arg.Is<Stream>(s => s == generatedStream)
        );

        // Проверяем, что репозиторий получил новый WordCloud
        await _repository.Received(1).AddAsync(Arg.Is<WordCloud>(wc =>
            wc.FileId == fileId
        ));
    }
}