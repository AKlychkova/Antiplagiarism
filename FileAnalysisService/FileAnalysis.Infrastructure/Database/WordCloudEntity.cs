using System.ComponentModel.DataAnnotations;

namespace FileAnalysis.Infrastructure.Database;

public sealed class WordCloudEntity
{
    [Key]
    public Guid FileId { get; init; }
    
    [Required]
    [MaxLength(500)]
    public string Location { get; init; } = string.Empty;
}