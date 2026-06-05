using MiniRUDP.Core;

namespace MiniRUDP;

public sealed class ConnectionRequestPacket : IPacket
{
    private readonly ConnectionKey _connectionKey;
    
    public int PacketTypeId { get; }

    public ConnectionRequestPacket(ConnectionKey connectionKey)
    {
        _connectionKey = connectionKey;
    }

    public int Write(Span<byte> buffer)
    {
        int bitOffset = 0;

        bitOffset += PacketTypeSegment.Write(buffer, bitOffset, (uint)PacketTypeId);
        bitOffset += ConnectionKeySegment.Write(buffer, bitOffset, _connectionKey);
        bitOffset += ReliabilitySegment.Write(buffer, bitOffset);

        return bitOffset;
    }

    public bool TryRead(ReadOnlySpan<byte> buffer)
    {
        int bitOffset = 0;

        if (!PacketTypeSegment.TryRead(buffer, ref bitOffset, out uint packetType))
            return false;

        if (packetType != (uint)PacketTypeId)
            return false;
        
        if(!ConnectionKeySegment.TryRead(buffer, ref bitOffset, out ConnectionKey connectionKey))
            return false;

        if (!connectionKey.Equals(_connectionKey))
            return false;

        return true;
    }
}