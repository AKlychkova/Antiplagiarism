namespace FileAnalysis.Entities;

public sealed class StoragePath : IEquatable<StoragePath>
{
    public IReadOnlyList<string> Segments { get; }
    
    public StoragePath(IReadOnlyCollection<string> segments)
    {
        if (segments is null || segments.Count == 0)
            throw new ArgumentException("Path must contain at least one segment");

        Segments = segments.Select(ValidateSegment).ToList();
    }

    public StoragePath(params string[] segments) : this(segments.ToList()) { }

    private static string ValidateSegment(string segment)
    {
        segment = segment.Trim();
        
        if (string.IsNullOrWhiteSpace(segment))
            throw new ArgumentException("Path segment cannot be empty");

        if (segment.Contains('/') || segment.Contains('\\'))
            throw new ArgumentException("Segment must not contain separators");

        if (segment is "." or "..")
            throw new ArgumentException("Invalid path segment");

        return segment;
    }
    
    public bool Equals(StoragePath? other) => other is not null && Segments.SequenceEqual(other.Segments);

    public override bool Equals(object? obj) => Equals(obj as StoragePath);

    public override int GetHashCode() => Segments.Aggregate(0, HashCode.Combine);
}