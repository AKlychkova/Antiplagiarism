namespace FileAnalysis.UseCases.WordClouds;

public interface IWordCloudApiConnector
{
    Task<Stream> GenerateWordCloudAsync(Stream fileContent);
}