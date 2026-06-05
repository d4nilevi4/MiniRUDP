using MiniRUDP.Core;

namespace MiniRUDP;

public sealed class ConnectionResponsePacket : IPacket
{
    private readonly ConnectionKey _connectionKey;

    public int PacketTypeId => (int)PacketType.ConnectionResponse;

    public int Write(Span<byte> buffer)
    {
        int bitOffset = 0;

        bitOffset += PacketTypeSegment.Write(buffer, bitOffset, (uint)PacketTypeId);

        return bitOffset;
    }

    public bool TryRead(ReadOnlySpan<byte> buffer)
    {
        int bitOffset = 0;

        if (!PacketTypeSegment.TryRead(buffer, ref bitOffset, out uint packetType))
            return false;

        if (packetType != (uint)PacketTypeId)
            return false;

        return true;
    }
}