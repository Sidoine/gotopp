namespace GotoPP;

internal sealed class ClrObjectInstance(Type type,object instance)
{
    public Type Type { get; }=type;
    public object Instance { get; }=instance;
}
