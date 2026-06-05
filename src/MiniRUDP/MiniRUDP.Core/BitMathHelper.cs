namespace MiniRUDP.Core;

public static class BitMathHelper
{
    public static void WriteBits(Span<byte> buffer, int bitOffset, uint value, int bitCount)
    {
        for (int i = 0; i < bitCount; i++)
        {
            int bit = (int)((value >> (bitCount - 1 - i)) & 1u);
            int pos = bitOffset + i;
            int mask = 1 << (7 - (pos & 7));
            if (bit != 0) buffer[pos >> 3] |= (byte)mask;
            else buffer[pos >> 3] &= (byte)~mask;
        }
    }
    
    public static bool TryReadBits(ReadOnlySpan<byte> buffer, int bitOffset, int bitCount, out uint value)
    {
        value = 0;
        if (bitOffset < 0 || bitCount < 0 || bitCount > 32 || bitOffset + bitCount > buffer.Length * 8)
            return false;

        for (int i = 0; i < bitCount; i++)
        {
            int pos = bitOffset + i;
            int bit = (buffer[pos >> 3] >> (7 - (pos & 7))) & 1;
            value = (value << 1) | (uint)bit;
        }
        return true;
    }
}