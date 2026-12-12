namespace GotoPP;

public class BebePingouin
{
    private readonly Func<object?> read;
    private readonly Action<object?> write;
    private readonly Func<bool>? isValid;
    private readonly Func<int,BebePingouin>? advance;

    public BebePingouin()
    {
        object? value=0d;
        read=()=>value;
        write=updated=>value=updated;
        Description="baby penguin";
    }

    internal BebePingouin(Func<object?> read,Action<object?> write,string description,Func<bool>? isValid=null,object? key=null,Func<int,BebePingouin>? advance=null)
    {
        this.read=read;this.write=write;this.isValid=isValid;this.advance=advance;Description=description;Key=key;
    }

    public object? Read()=>read();
    public void Write(object? value)=>write(value);
    public string Description { get; }
    public bool IsValid=>isValid?.Invoke()??true;
    public object? Key { get; }
    public bool CanAdvance=>advance is not null;
    public BebePingouin Advance(int offset)=>advance?.Invoke(offset)??throw new Exception("reference cannot be advanced");
}
