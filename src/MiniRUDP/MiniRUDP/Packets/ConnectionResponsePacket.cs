using MiniRUDP.Core;

namespace MiniRUDP;

public struct ConnectionResponsePacket : IPacket
{
    private Packet<PacketTypeSegment> _inner;

    public int PacketTypeId => _inner.PacketTypeId;

    public ConnectionResponsePacket()
    {
        _inner = new Packet<PacketTypeSegment>(
            (int)PacketType.ConnectionResponse,
            new PacketTypeSegment((uint)PacketType.ConnectionResponse));
    }

    public int Write(Span<byte> buffer)
    {
        return _inner.Write(buffer);
    }

    public bool TryRead(ReadOnlySpan<byte> buffer)
    {
        if (!_inner.TryRead(buffer))
            return false;

        return _inner.A.PacketType == (uint)PacketType.ConnectionResponse;
    }
}
