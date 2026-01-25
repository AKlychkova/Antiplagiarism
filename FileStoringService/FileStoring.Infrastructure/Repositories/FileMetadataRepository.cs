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
    
    public async Task<FileMetadata?> GetByHashAsync(string hash)
    {
        var entity = await _dbContext.Files
            .FirstOrDefaultAsync(f => f.Hash == hash);

        return entity?.ToDomain();
    }

    public async Task<FileMetadata?> GetByIdAsync(Guid id)
    {
        var entity = await _dbContext.Files
            .FirstOrDefaultAsync(f => f.Id == id);

        return entity?.ToDomain();
    }

    public async Task<FileMetadata> AddAsync(FileMetadata metadata)
    {
        var entity = new FileMetadataEntity
        {
            Name = metadata.Name,
            Location = metadata.Location,
            Hash = metadata.Hash,
        };
        
        await _dbContext.Files.AddAsync(entity);
        await  _dbContext.SaveChangesAsync();
        
        return entity.ToDomain();
    }
}