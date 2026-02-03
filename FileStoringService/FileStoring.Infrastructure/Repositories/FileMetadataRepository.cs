using FileStoring.Entities;
using FileStoring.Infrastructure.Database;
using FileStoring.Infrastructure.Mappings;
using FileStoring.UseCases.Files;
using Microsoft.EntityFrameworkCore;

namespace FileStoring.Infrastructure.Repositories;

public class FileMetadataRepository: IFileMetadataRepository
{
    private readonly AppDbContext _dbContext;
    
    public FileMetadataRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<FileMetadata?> GetByIdAsync(Guid id)
    {
        var entity = await _dbContext.Files
            .FirstOrDefaultAsync(f => f.Id == id);

        return entity?.ToDomain();
    }

    public async Task<string?> GetNameByIdAsync(Guid fileId)
    {
        string? name = await _dbContext.Files
            .Where(f => f.Id == fileId)
            .Select(f => f.Name)
            .FirstOrDefaultAsync();

        return name;
    }

    public async Task<FileMetadata> AddAsync(FileMetadata metadata)
    {
        var entity = new FileMetadataEntity
        {
            Name = metadata.Name,
            Location = metadata.Location.Segments.ToList()
        };
        
        await _dbContext.Files.AddAsync(entity);
        await  _dbContext.SaveChangesAsync();
        
        return entity.ToDomain();
    }
}