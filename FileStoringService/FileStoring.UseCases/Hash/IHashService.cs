namespace FileStoring.UseCases.Hash;

public interface IHashService
{
    Task<string> ComputeHashAsync(Stream stream);
}