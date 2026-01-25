using FileStoring.Entities;
using FileStoring.Infrastructure.Database;

namespace FileStoring.Infrastructure.Mappings;

public static class FileMapping
{
    public static FileMetadata ToDomain(this FileMetadataEntity entity) => new(
        id: entity.Id,
        name: entity.Name,
        location: entity.Location,
        hash: entity.Hash
    );

    public static FileMetadataEntity ToEntity(this FileMetadata domain) => new FileMetadataEntity
    {
        Id = domain.Id,
        Name = domain.Name,
        Location = domain.Location,
        Hash = domain.Hash
    };
}