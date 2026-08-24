using MiniRUDP.Core;

namespace MiniRUDP;

public struct ReliabilitySegment : IPacketSegment
{
    public const int SequenceBits = 16;
    public const int AckBits = 16;
    public const int AckBitfieldBits = 32;

    public ushort Sequence;
    public ushort Ack;
    public uint AckBitfield;

    public void Write(ref BitWriter writer)
    {
        writer.WriteBits(Sequence, SequenceBits);
        writer.WriteBits(Ack, AckBits);
        writer.WriteBits(AckBitfield, AckBitfieldBits);
    }

    public bool TryRead(ref BitReader reader)
    {
        if (!reader.TryReadBits(SequenceBits, out uint sequence))
            return false;

        if (!reader.TryReadBits(AckBits, out uint ack))
            return false;

        if (!reader.TryReadBits(AckBitfieldBits, out uint ackBitfield))
            return false;

        Sequence = (ushort)sequence;
        Ack = (ushort)ack;
        AckBitfield = ackBitfield;
        return true;
    }
}
