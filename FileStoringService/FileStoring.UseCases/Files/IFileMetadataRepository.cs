using FileStoring.Entities;

namespace FileStoring.UseCases.Files;

public interface IFileMetadataRepository
{
    Task<FileMetadata?> GetByHashAsync(string hash);
    Task<FileMetadata?> GetByIdAsync(Guid id);

    Task<FileMetadata> AddAsync(FileMetadata metadata);
}
