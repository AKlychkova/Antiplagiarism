using FileStoring.Entities;
using FileStoring.UseCases.Hash;

namespace FileStoring.UseCases.Files.Upload;

public sealed class UploadFileUseCase(
    IFileMetadataRepository metadataRepository,
    ILocalStorageService storageService,
    IHashService hashService) : IUploadFileUseCase
{
    public async Task<Guid> InvokeAsync(string name, Stream content)
    {
        string hash = await hashService.ComputeHashAsync(content);
        FileMetadata? existing = await metadataRepository.GetByHashAsync(hash);

        if (existing != null)
        {
            return existing.Id;
        }

        string location = GenerateLocation(hash);

        content.Position = 0;
        await storageService.SaveFileAsync(location, content);

        var metadata = new FileMetadata(name, location, hash);
        FileMetadata saved = await metadataRepository.AddAsync(metadata);
        return saved.Id;
    }

    private string GenerateLocation(string hash)
    {
        return Path.Combine(hash[..8], hash[8..16] + ".txt");
    }
}