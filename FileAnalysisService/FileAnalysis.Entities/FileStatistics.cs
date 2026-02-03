namespace FileAnalysis.Entities;

public sealed record FileStatistics(
    ulong ParagraphCount,
    ulong WordCount, 
    ulong CharacterCount
);