using FileAnalysis.Entities;

namespace FileStoring.UseCases.Files;

public interface ILocalStorageService
{
    Task SaveFileAsync(StoragePath location, Stream stream);
    Stream GetFileStream(StoragePath location);
}