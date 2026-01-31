using System.ComponentModel.DataAnnotations;

namespace FileAnalysis.Infrastructure.Database;

public sealed class AnalysisReportEntity
{
    [Key]
    public Guid FileId { get; init; }
    
    [Required]
    public ulong ParagraphCount { get; init; }
    
    [Required]
    public ulong WordCount { get; init; }
    
    [Required]
    public ulong CharacterCount { get; init; }

    [Required] 
    [MaxLength(64)]
    public string FileHash { get; init; } = string.Empty;

    [Required]
    public bool IsPlagiarised { get; init; }
}