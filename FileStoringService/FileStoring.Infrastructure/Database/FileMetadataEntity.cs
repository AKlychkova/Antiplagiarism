using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FileStoring.Infrastructure.Database;

public sealed class FileMetadataEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(500)]
    public string Location { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(64)]
    public string Hash { get; set; } = string.Empty;
}