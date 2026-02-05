using System.Net.Http.Json;
using FileAnalysis.UseCases.WordClouds;

namespace FileAnalysis.Infrastructure.Connectors;

public record WordCloudRequest(string Text, string Format, int Width, int Height);

public class WordCloudApiConnector : IWordCloudApiConnector
{
    private readonly HttpClient _httpClient;
    private const string Uri = "https://quickchart.io/wordcloud";

    public WordCloudApiConnector(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Stream> GenerateWordCloudAsync(Stream fileContent)
    {
        string text;
        using (var reader = new StreamReader(fileContent, leaveOpen: true))
        {
            text = await reader.ReadToEndAsync();
        }
        var request = new WordCloudRequest(
            Format: "png",
            Width: 1000,
            Height: 1000,
            Text: text
        );
        
        var response = await _httpClient.PostAsJsonAsync(Uri, request);
        response.EnsureSuccessStatusCode();
        
        var imageStream = new MemoryStream();
        await response.Content.CopyToAsync(imageStream);

        imageStream.Position = 0;
        return imageStream;
    }
}