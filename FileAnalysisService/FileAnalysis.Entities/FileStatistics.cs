namespace FileAnalysis.Entities;

public record FileStatistics(
    ulong ParagraphCount,
    ulong WordCount, 
    ulong CharacterCount
);