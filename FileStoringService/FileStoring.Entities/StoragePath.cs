namespace FileStoring.Entities;

public sealed class StoragePath : IEquatable<StoragePath>
{
    public IReadOnlyList<string> Segments { get; }
    private static readonly char[] InvalidPathChars = Path.GetInvalidPathChars();

    public StoragePath(IReadOnlyCollection<string> segments)
    {
        if (segments.Count == 0)
        {
            throw new ArgumentException("Path must contain at least one segment");
        }

        Segments = segments.Select(ValidateSegment).ToList();
    }

    public StoragePath(params string[] segments) : this(segments.ToList())
    {
    }

    private static string ValidateSegment(string segment)
    {
        segment = segment.Trim();

        if (string.IsNullOrEmpty(segment))
            throw new ArgumentException("Path segment cannot be empty");

        foreach (char c in segment)
        {
            if (InvalidPathChars.Contains(c))
            {
                throw new ArgumentException($"Segment {segment} must not contain {c}");
            }
        }

        return segment;
    }

    public bool Equals(StoragePath? other) => other is not null && Segments.SequenceEqual(other.Segments);

    public override bool Equals(object? obj) => Equals(obj as StoragePath);

    public override int GetHashCode() => Segments.Aggregate(0, HashCode.Combine);
}