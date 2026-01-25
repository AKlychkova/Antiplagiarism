namespace FileStoring.UseCases.DTOs;

public sealed record FileDto(
    string Name,
    Stream Content
);