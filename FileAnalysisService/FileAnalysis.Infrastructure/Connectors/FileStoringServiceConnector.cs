using System.Net.Http.Json;
using FileAnalysis.UseCases.DTOs;
using FileAnalysis.UseCases.Files;

namespace FileAnalysis.Infrastructure.Connectors;

public class FileStoringServiceConnector : IFileStoringServiceConnector
{
    private readonly HttpClient _httpClient;
    private const string DefaultFileName = "file.txt";

    public FileStoringServiceConnector(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    public async Task<FileDto> GetFileAsync(Guid fileId)
    {
        using var response = await _httpClient.GetAsync($"api/Files/Download/{fileId}");
        response.EnsureSuccessStatusCode();
        
        var fileName = response.Content.Headers.ContentDisposition?.FileName?.Trim('"') ?? DefaultFileName;
        
        var fileStream = new MemoryStream();
        await response.Content.CopyToAsync(fileStream);

        fileStream.Position = 0;
        return new FileDto(fileName, fileStream);
    }

    public async Task<string> GetFileNameAsync(Guid fileId)
    {
        return await _httpClient.GetStringAsync($"api/Files/name/{fileId}");
    }
}