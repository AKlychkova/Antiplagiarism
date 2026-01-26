namespace FileStoring.Entities;

/// <summary>
/// Метаданные файла в системе хранения
/// </summary>
public class FileMetadata
{
    public Guid Id { get; }
    public string Location { get; }
    public string Name { get; }
    
    public FileMetadata(Guid id, string name, string location)
    {
        Id = id;
        Name = name;
        Location = location;
    }

    public FileMetadata(string name, string location)
    {
        Id = Guid.Empty;
        Name = name;
        Location = location;
    }
}
