namespace GotoPP;

internal sealed class TypedArrayValue(string? typeName,int arrayDepth) : List<object?>
{
    public string? TypeName { get; }=typeName;
    public int ArrayDepth { get; }=arrayDepth;
}
