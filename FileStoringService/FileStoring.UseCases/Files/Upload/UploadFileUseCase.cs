using FileStoring.Entities;

namespace FileStoring.UseCases.Files.Upload;

public sealed class UploadFileUseCase(
    IFileMetadataRepository metadataRepository,
    ILocalStorageService storageService) : IUploadFileUseCase
{
    public async Task<Guid> InvokeAsync(string name, Stream content)
    {
        string location = GenerateLocation();

        content.Position = 0;
        await storageService.SaveFileAsync(location, content);

        var metadata = new FileMetadata(name, location);
        FileMetadata saved = await metadataRepository.AddAsync(metadata);
        return saved.Id;
    }

    private string GenerateLocation()
    {
        var now = DateTime.UtcNow;

        return Path.Combine(
            "storage",
            now.Year.ToString(),
            now.Month.ToString("D2"),
            now.Day.ToString("D2"),
            Path.GetRandomFileName() + ".txt"
        );
    }
}