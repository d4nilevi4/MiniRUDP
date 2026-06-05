namespace MiniRUDP;

public static class ReliabilitySegment
{
    public static int Write(Span<byte> buffer, int bitOffset)
    {
        throw new NotImplementedException();
    }

    public static bool TryRead(ReadOnlySpan<byte> buffer, ref int bitOffset)
    {
        throw new NotImplementedException();
    }
}