namespace FileStoring.Entities;

public class FileMetadata
{
    public Guid Id { get; }
    public StoragePath Location { get; }
    public string Name { get; }
    
    public FileMetadata(Guid id, string name, StoragePath location)
    {
        if (!name.EndsWith(".txt"))
        {
            throw new ArgumentException("File must be in .txt format", nameof(name));
        }
        
        Id = id;
        Name = name;
        Location = location;
    }

    public FileMetadata(string name, StoragePath location) : this
    (
        Guid.Empty,
        name,
        location
    ) { }
}
