using MiniRUDP.Core;

namespace MiniRUDP;

public struct PacketTypeSegment : IPacketSegment
{
    public const int Size = 8;

    public uint PacketType;

    public PacketTypeSegment(uint packetType)
    {
        PacketType = packetType;
    }

    public void Write(ref BitWriter writer)
    {
        writer.WriteBits(PacketType, Size);
    }

    public bool TryRead(ref BitReader reader)
    {
        return reader.TryReadBits(Size, out PacketType);
    }
}
