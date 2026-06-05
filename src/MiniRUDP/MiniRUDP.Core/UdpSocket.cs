using System.Net;
using System.Net.Sockets;

namespace MiniRUDP.Core;

public sealed class UdpSocket : IDisposable
{
    private Socket _socket;

    public UdpSocket()
    {
        _socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        _socket.Blocking = false;
    }

    public void Bind(int port)
    {
        _socket.Bind(new IPEndPoint(IPAddress.Any, port));
    }

    public void Send(SocketAddress address, ReadOnlySpan<byte> data)
    {
        _socket.SendTo(data, SocketFlags.None, address);
    }

    public int Receive(Span<byte> buffer, SocketAddress bufferAddress)
    {
        try
        {
            if (_socket.Available > 0)
            {
                var receivedBytes = _socket.ReceiveFrom(buffer, SocketFlags.None, bufferAddress);
                return receivedBytes;
            }
        }
        catch (SocketException ex)
        {
        }
        catch (ObjectDisposedException)
        {
        }
        catch (Exception e)
        {
        }

        return 0;
    }

    public void Dispose()
    {
        _socket.Close();
        _socket.Dispose();
    }
}