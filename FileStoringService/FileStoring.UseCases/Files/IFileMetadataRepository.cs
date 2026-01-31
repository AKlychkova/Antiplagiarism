using FileStoring.Entities;

namespace FileStoring.UseCases.Files;

public interface IFileMetadataRepository
{
    Task<FileMetadata?> GetByIdAsync(Guid id);

    Task<FileMetadata> AddAsync(FileMetadata metadata);
    Task<string?> GetNameByIdAsync(Guid id);
}
