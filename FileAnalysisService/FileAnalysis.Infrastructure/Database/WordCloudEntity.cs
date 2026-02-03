using System.ComponentModel.DataAnnotations;

namespace FileAnalysis.Infrastructure.Database;

public sealed class WordCloudEntity
{
    [Key]
    public Guid FileId { get; init; }
    
    [Required]
    public List<string> Location { get; init; } = new();
}