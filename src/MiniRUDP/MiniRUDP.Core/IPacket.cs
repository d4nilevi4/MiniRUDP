namespace MiniRUDP.Core;

public interface IPacket
{
    int PacketTypeId { get; }
    int Write(Span<byte> buffer);
    bool TryRead(ReadOnlySpan<byte> buffer);
}