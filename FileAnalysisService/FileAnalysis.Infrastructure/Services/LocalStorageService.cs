using FileAnalysis.Entities;
using FileStoring.UseCases.Files;

namespace FileAnalysis.Infrastructure.Services;

public class LocalStorageService: ILocalStorageService
{
    public async Task SaveFileAsync(StoragePath location, Stream stream)
    {
        string locationStr = Path.Combine(location.Segments.ToArray());
        
        var directory = Path.GetDirectoryName(locationStr);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await using var fileStream = new FileStream(
            locationStr,
            FileMode.Create,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 81920,
            useAsync: true);
        
        stream.Position = 0;
        await stream.CopyToAsync(fileStream);
    }

    public Stream GetFileStream(StoragePath location)
    {
        string locationStr = Path.Combine(location.Segments.ToArray());
        if (!File.Exists(locationStr))
        {
            throw new FileNotFoundException($"File not found at {location}");
        }

        return new FileStream(
            locationStr,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 81920,
            useAsync: true
        );
    }
}