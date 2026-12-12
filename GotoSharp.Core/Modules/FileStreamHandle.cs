using System.Globalization;
using System.Text;

namespace GotoPP;

internal sealed class FileStreamHandle
{
    private TextReader? reader;
    private TextWriter? writer;
    private Stream? binaryStream;
    private bool ownsStream;
    private bool binary;
    public FileStreamHandle() { }
    public FileStreamHandle(TextReader value){reader=value;}
    public FileStreamHandle(TextWriter value){writer=value;}
    public bool EndOfFile=>reader?.Peek()<0;
    public bool IsOpen=>reader is not null||writer is not null;
    public double Size=>binaryStream is FileStream file?file.Length:0d;
    public void Open(IReadOnlyList<object?> args)
    {
        if(args.Count==0)throw new Exception("passez le nom du fichier en paramètre");
        Close();var path=ToText(args[0]);int access=args.Count>1?ToInt(args[1]):0;binary=args.Count>2&&ToInt(args[2])!=0;
        FileStream file;
        try{file=new FileStream(path,access==0?FileMode.Open:FileMode.Create,access==0?FileAccess.Read:FileAccess.Write,FileShare.Read);}
        catch(IOException){return;}
        binaryStream=file;ownsStream=true;
        if(access==0)reader=new StreamReader(file,Encoding.UTF8,true,1024,leaveOpen:true);
        else writer=new StreamWriter(file,new UTF8Encoding(false),1024,leaveOpen:true);
    }
    public object ReadText(IReadOnlyList<object?> args)=>reader?.ReadLine()??string.Empty;
    public object ReadNumber(IReadOnlyList<object?> args)=>(double)StandardFunctions.ParseIntegerPrefix(reader?.ReadLine()??string.Empty);
    public void WriteText(IReadOnlyList<object?> args)
    {
        if(writer is null)throw new Exception("fichier non ouvert en écriture");
        foreach(var value in args)writer.Write(ToText(value));writer.Flush();
    }
    public void Close()
    {
        if(ownsStream){writer?.Dispose();reader?.Dispose();binaryStream?.Dispose();}
        ownsStream=false;binaryStream=null;reader=null;writer=null;
    }
    private static string ToText(object? value)=>value switch{CharacterValue c=>c.Value.ToString(),ChanceValue c=>c.Value.ToString("F6",CultureInfo.InvariantCulture),_=>Convert.ToString(value,CultureInfo.InvariantCulture)??string.Empty};
    private static int ToInt(object? value)=>Convert.ToInt32(value is ChanceValue c?c.Value:value,CultureInfo.InvariantCulture);
}
