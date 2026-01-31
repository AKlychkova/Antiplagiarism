namespace FileAnalysis.UseCases.WordClouds.Get;

public interface IGetWordCloudUseCase
{
    Task<Stream> InvokeAsync(Guid fileId);
}