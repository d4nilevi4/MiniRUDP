namespace MiniRUDP;

public class ConnectionKey : IEquatable<ConnectionKey>
{
    private readonly byte[] _key;

    public int BitSize => _key.Length * 8;
    public ReadOnlySpan<byte> Key => _key;

    public ConnectionKey(byte[] key)
    {
        _key = key;
    }

    public bool Equals(ConnectionKey? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return _key.AsSpan().SequenceEqual(other._key);
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((ConnectionKey)obj);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.AddBytes(_key);
        return hash.ToHashCode();
    }
}