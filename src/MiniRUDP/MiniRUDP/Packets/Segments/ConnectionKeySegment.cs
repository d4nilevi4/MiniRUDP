namespace MiniRUDP;

public static class ConnectionKeySegment
{
    public static int Write(Span<byte> buffer, int bitOffset, ConnectionKey connectionKey)
    {
        throw new NotImplementedException();
    }

    public static bool TryRead(ReadOnlySpan<byte> buffer, ref int bitOffset, out ConnectionKey connectionKey)
    {
        throw new NotImplementedException();
    }
}