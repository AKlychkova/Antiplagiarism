using FileAnalysis.UseCases.DTOs;

namespace FileAnalysis.UseCases.Files;

public interface IFileStoringServiceConnector
{
    Task<FileDto> GetFileAsync(Guid fileId);
    Task<string> GetFileNameAsync(Guid fileId);
}