using MiniRUDP.Core;

namespace MiniRUDP;

public struct ConnectionRequestPacket : IPacket
{
    private Packet<PacketTypeSegment, ConnectionKeySegment, ReliabilitySegment> _inner;
    private readonly ConnectionKey _expectedKey;

    public int PacketTypeId => _inner.PacketTypeId;
    public ConnectionKey ConnectionKey => _inner.B.Key;
    public ReliabilitySegment Reliability => _inner.C;

    public ConnectionRequestPacket(ConnectionKey connectionKey)
    {
        _expectedKey = connectionKey;
        _inner = new Packet<PacketTypeSegment, ConnectionKeySegment, ReliabilitySegment>(
            (int)PacketType.ConnectionRequest,
            new PacketTypeSegment((uint)PacketType.ConnectionRequest),
            new ConnectionKeySegment(connectionKey),
            new ReliabilitySegment());
    }

    public int Write(Span<byte> buffer)
    {
        return _inner.Write(buffer);
    }

    public bool TryRead(ReadOnlySpan<byte> buffer)
    {
        if (!_inner.TryRead(buffer))
            return false;

        if (_inner.A.PacketType != (uint)PacketType.ConnectionRequest)
            return false;

        return _inner.B.Key.Equals(_expectedKey);
    }
}
