using System.Security.Cryptography;
using FileAnalysis.UseCases.Hash;

namespace FileAnalysis.Infrastructure.Hash;

public class HashService : IHashService
{
    public async Task<string> ComputeHashAsync(Stream stream)
    {
        stream.Position = 0;
        using var sha256 = SHA256.Create();
        var hash = await sha256.ComputeHashAsync(stream);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}