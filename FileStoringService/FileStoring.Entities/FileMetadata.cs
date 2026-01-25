namespace FileStoring.Entities;

/// <summary>
/// Метаданные файла в системе хранения
/// </summary>
public class FileMetadata
{
    public Guid Id { get; }
    public string Location { get; }
    public string Name { get; }
    public string Hash { get; }
    
    public FileMetadata(Guid id, string name, string location, string hash)
    {
        Id = id;
        Name = name;
        Location = location;
        Hash = hash;
    }

    public FileMetadata(string name, string location, string hash)
    {
        Id = Guid.Empty;
        Name = name;
        Location = location;
        Hash = hash;
    }
}
