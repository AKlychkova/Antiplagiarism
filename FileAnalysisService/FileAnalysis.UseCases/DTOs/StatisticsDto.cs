namespace FileAnalysis.UseCases.DTOs;

public sealed record StatisticsDto(
    ulong ParagraphCount,
    ulong WordCount, 
    ulong CharacterCount
);