using System.Net;
using System.Net.Sockets;

namespace GotoPP;

internal sealed class SocketShoe
{
    private TcpListener? listener;
    public void Listen(int port){listener?.Stop();listener=new TcpListener(IPAddress.Any,port);listener.Start(3);}
    public TcpClient Accept()=>listener?.AcceptTcpClient()??throw new Exception("la chaussette n'a pas été tricotée");
}
