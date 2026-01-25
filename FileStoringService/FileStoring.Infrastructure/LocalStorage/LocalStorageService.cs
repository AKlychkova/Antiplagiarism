using FileStoring.UseCases.Files;

namespace FileStoring.Infrastructure.LocalStorage;

public class LocalStorageService : ILocalStorageService
{
    public async Task SaveFileAsync(string location, Stream stream)
    {
        var directory = Path.GetDirectoryName(location);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        if (stream.CanSeek)
        {
            stream.Position = 0;
        }

        await using var fileStream = new FileStream(
            location,
            FileMode.Create,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 81920,
            useAsync: true);

        await stream.CopyToAsync(fileStream);
    }

    public Stream GetFileStream(string location)
    {
        if (!File.Exists(location))
        {
            throw new FileNotFoundException($"File not found at {location}");
        }

        return new FileStream(
            location,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 81920,
            useAsync: true
        );
    }
}