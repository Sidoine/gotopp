namespace GotoPP;

internal sealed class GotoModuleDefinition(string name)
{
    public string Name { get; }=name;
    public Dictionary<string,Func<GotoModuleCallContext,IReadOnlyList<object?>,object?>> Functions { get; }=new(StringComparer.Ordinal);
    public Dictionary<string,GotoModuleTypeDefinition> Types { get; }=new(StringComparer.Ordinal);
    public Dictionary<string,Type> ClrTypes { get; }=new(StringComparer.Ordinal);
}
