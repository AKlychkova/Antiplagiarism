using FileAnalysis.Entities;

namespace FileAnalysis.UseCases.WordClouds;

public interface IWordCloudRepository
{
    Task<WordCloud?> GetByFileIdAsync(Guid fileId);
    Task AddAsync(WordCloud wordCloud);
}