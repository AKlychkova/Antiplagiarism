using System.Security.Cryptography;
using FileStoring.UseCases.Hash;

namespace FileStoring.Infrastructure.Hash;

public class HashService: IHashService
{
    public async Task<string> ComputeHashAsync(Stream stream)
    {
        using var sha256 = SHA256.Create();
        var hash = await sha256.ComputeHashAsync(stream);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}