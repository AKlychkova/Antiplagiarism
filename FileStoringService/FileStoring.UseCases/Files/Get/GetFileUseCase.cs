using FileStoring.Entities;
using FileStoring.UseCases.DTOs;

namespace FileStoring.UseCases.Files.Get;

public class GetFileUseCase(
    IFileMetadataRepository metadataRepository,
    ILocalStorageService storageService): IGetFileUseCase
{
    public async Task<FileDto> InvokeAsync(Guid id)
    {
        FileMetadata? metadata = await metadataRepository.GetByIdAsync(id);

        if (metadata == null)
        {
            throw new FileNotFoundException($"File with id {id} not found");
        }

        Stream content = storageService.GetFileStream(metadata.Location);
        return new FileDto(metadata.Name, content);
    }
}