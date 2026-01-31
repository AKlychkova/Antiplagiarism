namespace FileAnalysis.UseCases.DTOs;

public sealed record FileDto(
    string Name,
    Stream Content
) : IDisposable
{
    public void Dispose()
    {
        Content.Dispose();
    }
}