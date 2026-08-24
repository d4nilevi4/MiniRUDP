namespace MiniRUDP.Core;

public struct Packet<TA> : IPacket
    where TA : struct, IPacketSegment
{
    public TA A;

    public int PacketTypeId { get; }

    public Packet(int packetTypeId, TA a)
    {
        PacketTypeId = packetTypeId;
        A = a;
    }

    public int Write(Span<byte> buffer)
    {
        var writer = new BitWriter(buffer);
        A.Write(ref writer);
        return writer.BitsWritten;
    }

    public bool TryRead(ReadOnlySpan<byte> buffer)
    {
        var reader = new BitReader(buffer);
        return A.TryRead(ref reader);
    }
}

public struct Packet<TA, TB, TC> : IPacket
    where TA : struct, IPacketSegment
    where TB : struct, IPacketSegment
    where TC : struct, IPacketSegment
{
    public TA A;
    public TB B;
    public TC C;

    public int PacketTypeId { get; }

    public Packet(int packetTypeId, TA a, TB b, TC c)
    {
        PacketTypeId = packetTypeId;
        A = a;
        B = b;
        C = c;
    }

    public int Write(Span<byte> buffer)
    {
        var writer = new BitWriter(buffer);
        A.Write(ref writer);
        B.Write(ref writer);
        C.Write(ref writer);
        return writer.BitsWritten;
    }

    public bool TryRead(ReadOnlySpan<byte> buffer)
    {
        var reader = new BitReader(buffer);
        return A.TryRead(ref reader) && B.TryRead(ref reader) && C.TryRead(ref reader);
    }
}
