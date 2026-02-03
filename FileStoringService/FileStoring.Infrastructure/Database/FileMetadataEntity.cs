using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FileStoring.Infrastructure.Database;

public sealed class FileMetadataEntity
{
    public Guid Id { get; init; } = Guid.NewGuid();
    
    [Required]
    [MaxLength(255)]
    public string Name { get; init; } = string.Empty;
    
    [Required]
    public List<string> Location { get; init; } = new();
}