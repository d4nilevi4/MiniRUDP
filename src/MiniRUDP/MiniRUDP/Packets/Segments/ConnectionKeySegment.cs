using MiniRUDP.Core;

namespace MiniRUDP;

public struct ConnectionKeySegment : IPacketSegment
{
    public const int KeySizeBytes = 8;

    public ConnectionKey Key;

    public ConnectionKeySegment(ConnectionKey key)
    {
        Key = key;
    }

    public void Write(ref BitWriter writer)
    {
        if (Key.Key.Length != KeySizeBytes)
            throw new ArgumentException($"Connection key must be {KeySizeBytes} bytes.", nameof(Key));

        writer.WriteBytes(Key.Key);
    }

    public bool TryRead(ref BitReader reader)
    {
        Span<byte> buffer = stackalloc byte[KeySizeBytes];

        if (!reader.TryReadBytes(buffer))
            return false;

        Key = new ConnectionKey(buffer.ToArray());
        return true;
    }
}
