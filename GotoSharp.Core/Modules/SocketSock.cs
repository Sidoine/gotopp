using System.Net.Sockets;
using System.Text;

namespace GotoPP;

internal sealed class SocketSock
{
    private TcpClient? client;
    public SocketSock() { }
    public SocketSock(TcpClient accepted)=>client=accepted;
    private NetworkStream? Stream=>client?.Connected==true?client.GetStream():null;
    public void Connect(string host,int port){Close();client=new TcpClient();client.Connect(host,port);}
    public void Send(string value)
    {
        var stream=Stream??throw new Exception("la chaussette n'a pas été ouverte");var bytes=Encoding.UTF8.GetBytes(value);stream.Write(bytes);
    }
    public string Receive()
    {
        var stream=Stream??throw new Exception("la chaussette est fermée");var bytes=new byte[65536];int count=stream.Read(bytes,0,bytes.Length);
        if(count<=0)throw new Exception("Connexion interrompue");return Encoding.UTF8.GetString(bytes,0,count);
    }
    public string ReadLine()
    {
        var stream=Stream??throw new Exception("la chaussette est fermée");using var result=new MemoryStream();
        while(true){int value=stream.ReadByte();if(value<0)throw new Exception("Connexion interrompue");result.WriteByte((byte)value);if(value=='\n')return Encoding.UTF8.GetString(result.ToArray());}
    }
    public void Close(){client?.Dispose();client=null;}
}
