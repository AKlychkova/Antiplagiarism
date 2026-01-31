using FileAnalysis.Entities;
using FileAnalysis.UseCases.DTOs;
using FileAnalysis.UseCases.Files;
using FileStoring.UseCases.Files;

namespace FileAnalysis.UseCases.WordClouds.Get;

public class GetWordCloudUseCase(
    IWordCloudRepository repository,
    ILocalStorageService storageService,
    IWordCloudApiConnector wordCloudConnector,
    IFileStoringServiceConnector fileStoringConnector) : IGetWordCloudUseCase
{
    public async Task<Stream> InvokeAsync(Guid fileId)
    {
        WordCloud? existed = await repository.GetByFileIdAsync(fileId);
        if (existed != null)
        {
            return storageService.GetFileStream(existed.Location);
        }
        
        return await CreateWordCloudAsync(fileId);
    }

    private async Task<Stream> CreateWordCloudAsync(Guid fileId)
    {
        using FileDto file = await fileStoringConnector.GetFileAsync(fileId);
        Stream wordCloud = await wordCloudConnector.GenerateWordCloudAsync(file.Content);
        await SaveCloudAsync(fileId, wordCloud);
        wordCloud.Position = 0;
        return wordCloud;
    }

    private async Task SaveCloudAsync(Guid fileId, Stream wordCloudStream)
    {
        string location = GenerateLocation(fileId);
        await storageService.SaveFileAsync(location, wordCloudStream);
        await repository.AddAsync(new WordCloud(fileId, location));
    } 

    private string GenerateLocation(Guid fileId)
    {
        var now = DateTime.UtcNow;

        return Path.Combine(
            "wordClouds",
            now.Year.ToString(),
            now.Month.ToString("D2"),
            now.Day.ToString("D2"),
            fileId + ".png"
        );
    }
}