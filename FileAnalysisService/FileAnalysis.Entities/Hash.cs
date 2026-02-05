namespace FileAnalysis.Entities;

public sealed class Hash : IEquatable<Hash>, IEquatable<string>
{
    public byte[] Value { get; }

    public Hash(byte[] value)
    {
        if (value.Length != 32)
        {
            throw new ArgumentException("SHA-256 hash must be 32 bytes.");
        }

        Value = value.ToArray();
    }

    public Hash(string hexStringValue) : this(Convert.FromHexString(hexStringValue)) { }

    public static explicit operator string(Hash hash) => hash.ToString();

    public override string ToString() => Convert.ToHexString(Value);
    public override bool Equals(object? obj) => Equals(obj as Hash);
    public bool Equals(Hash? other) => other is not null && Value.SequenceEqual(other.Value);
    public bool Equals(string? hexString)
    {
        if (hexString is null) return false;
        if (hexString.Length != 64) return false;
        try
        {
            var bytes = Convert.FromHexString(hexString);
            return Value.SequenceEqual(bytes);
        }
        catch (FormatException)
        {
            return false;
        }
    }
    
    public static bool operator ==(Hash? left, Hash? right) => Equals(left, right);
    public static bool operator !=(Hash? left, Hash? right) => !Equals(left, right);
    public static bool operator ==(Hash? hash, string? hex) => hash?.Equals(hex) ?? hex is null;
    public static bool operator !=(Hash? hash, string? hex) => !(hash == hex);
    
    public override int GetHashCode()
    {
        unchecked
        {
            int hash = 17;
            for (int i = 0; i < Value.Length; i++)
                hash = hash * 31 + Value[i];
            return hash;
        }   
    }
    
    public static Hash Empty => new Hash(new byte[32]);
}
