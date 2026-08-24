namespace MiniRUDP.Core;

public ref struct BitReader
{
    private readonly ReadOnlySpan<byte> _buffer;
    private int _bitOffset;

    public BitReader(ReadOnlySpan<byte> buffer)
    {
        _buffer = buffer;
        _bitOffset = 0;
    }

    public int BitsRead => _bitOffset;

    public bool TryReadBits(int bitCount, out uint value)
    {
        if (!BitMathHelper.TryReadBits(_buffer, _bitOffset, bitCount, out value))
            return false;

        _bitOffset += bitCount;
        return true;
    }

    public bool TryReadBytes(scoped Span<byte> destination)
    {
        for (int i = 0; i < destination.Length; i++)
        {
            if (!TryReadBits(8, out uint value))
                return false;

            destination[i] = (byte)value;
        }

        return true;
    }
}
