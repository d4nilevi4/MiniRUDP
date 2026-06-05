using MiniRUDP.Core;

namespace MiniRUDP;

public static class PacketTypeSegment
{
    public const int Size = 8;

    public static int Write(Span<byte> buffer, int bitOffset, uint packetType)
    {
        BitMathHelper.WriteBits(buffer, bitOffset, packetType, Size);
        return Size;
    }

    public static bool TryRead(ReadOnlySpan<byte> buffer, ref int bitOffset, out uint packetType)
    {
        packetType = unchecked((uint)-1);

        if (!BitMathHelper.TryReadBits(buffer, bitOffset, Size, out uint value))
            return false;

        packetType = value;
        bitOffset += Size;
        return true;
    }
}