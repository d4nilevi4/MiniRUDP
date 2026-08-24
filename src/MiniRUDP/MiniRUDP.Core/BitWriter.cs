namespace MiniRUDP.Core;

public ref struct BitWriter
{
    private readonly Span<byte> _buffer;
    private int _bitOffset;

    public BitWriter(Span<byte> buffer)
    {
        _buffer = buffer;
        _bitOffset = 0;
    }

    public int BitsWritten => _bitOffset;

    public void WriteBits(uint value, int bitCount)
    {
        BitMathHelper.WriteBits(_buffer, _bitOffset, value, bitCount);
        _bitOffset += bitCount;
    }

    public void WriteBytes(ReadOnlySpan<byte> bytes)
    {
        foreach (byte b in bytes)
            WriteBits(b, 8);
    }
}
