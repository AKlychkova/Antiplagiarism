namespace FileAnalysis.UseCases.Hash;

public interface IHashService
{
    Task<string> ComputeHashAsync(Stream stream);
}