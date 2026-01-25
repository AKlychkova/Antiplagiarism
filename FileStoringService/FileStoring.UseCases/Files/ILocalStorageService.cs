namespace FileStoring.UseCases.Files;

public interface ILocalStorageService
{
    Task SaveFileAsync(string location, Stream stream);
    string GetFullPath(string location);
}