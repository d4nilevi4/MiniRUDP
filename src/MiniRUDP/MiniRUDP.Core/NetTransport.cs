using System.Net;
using System.Net.Sockets;

namespace MiniRUDP.Core;

public sealed class NetTransport : IDisposable
{
    private UdpSocket _socketV4;
    private SocketAddress _bufferAddressV4;

    private byte[] _buffer;

    public event Action<SocketAddress, ReadOnlySpan<byte>>? MessageReceived;

    public NetTransport(int port)
    {
        _socketV4 = new UdpSocket();
        _bufferAddressV4 = new SocketAddress(AddressFamily.InterNetwork);

        _socketV4.Bind(port);

        _buffer = new byte[1500];
    }

    public void Send(SocketAddress address, ReadOnlySpan<byte> data)
    {
        _socketV4.Send(address, data);
    }

    public void PollEvents()
    {
        while (true)
        {
            int n = _socketV4.Receive(_buffer, _bufferAddressV4);
            
            if (n <= 0) 
                break;
            
            MessageReceived?.Invoke(_bufferAddressV4, _buffer.AsSpan(0, n));
        }
    }
    public void Dispose()
    {
        _socketV4.Dispose();
    }
}