namespace MiniRUDP.Core;

public interface IPacketSegment
{
    void Write(ref BitWriter writer);
    bool TryRead(ref BitReader reader);
}
