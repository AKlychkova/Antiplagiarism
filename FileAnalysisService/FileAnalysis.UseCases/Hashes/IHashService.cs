using FileAnalysis.Entities;

namespace FileAnalysis.UseCases.Hashes;

public interface IHashService
{
    Task<Hash> ComputeHashAsync(Stream stream);
}