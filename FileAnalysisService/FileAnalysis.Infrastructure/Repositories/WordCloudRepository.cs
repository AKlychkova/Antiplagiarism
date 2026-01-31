using FileAnalysis.Entities;
using FileAnalysis.Infrastructure.Database;
using FileAnalysis.Infrastructure.Mappings;
using FileAnalysis.UseCases.WordClouds;
using Microsoft.EntityFrameworkCore;

namespace FileAnalysis.Infrastructure.Repositories;

public class WordCloudRepository: IWordCloudRepository
{
    private readonly AppDbContext _dbContext;

    public WordCloudRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task<WordCloud?> GetByFileIdAsync(Guid fileId)
    {
        var entity = await _dbContext.WordClouds
            .FirstOrDefaultAsync(x => x.FileId == fileId);

        return entity?.ToDomain();
    }

    public async Task AddAsync(WordCloud wordCloud)
    {
        await _dbContext.WordClouds.AddAsync(wordCloud.ToEntity());
        await _dbContext.SaveChangesAsync();
    }
}