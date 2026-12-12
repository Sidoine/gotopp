namespace GotoPP;

internal sealed class RecordValue(string typeName,bool isTypeProxy=false)
{
    public string TypeName { get; }=typeName;
    public bool IsTypeProxy { get; }=isTypeProxy;
    public System.Collections.Concurrent.ConcurrentDictionary<string,object?> Fields { get; }=new(StringComparer.Ordinal);
    public Dictionary<string,int> Methods { get; }=new(StringComparer.Ordinal);
    public IReadOnlyList<string> AnonymousFieldNames { get; init; }=[];
}
