namespace FileAnalysis.Entities;

public sealed class Hash : IEquatable<Hash>
{
    public string Value { get; }

    public Hash(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Hash cannot be empty", nameof(value));
        }

        if (value.Length != 64)
        {
            throw new ArgumentException("Invalid hash length", nameof(value));
        }

        Value = value;
    }
    
    public static implicit operator Hash(string value) => new Hash(value);

    public static explicit operator string(Hash hash) => hash.Value;

    public override string ToString() => Value;

    public bool Equals(Hash? other) => other is not null && Value == other.Value;

    public override bool Equals(object? obj) => Equals(obj as Hash);

    public override int GetHashCode() => Value.GetHashCode();
}
