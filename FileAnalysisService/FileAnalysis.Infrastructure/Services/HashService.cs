using System.Security.Cryptography;
using FileAnalysis.Entities;
using FileAnalysis.UseCases.Hashes;

namespace FileAnalysis.Infrastructure.Services;

public class HashService : IHashService
{
    public async Task<Hash> ComputeHashAsync(Stream stream)
    {
        stream.Position = 0;
        using var sha256 = SHA256.Create();
        var hash = await sha256.ComputeHashAsync(stream);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}