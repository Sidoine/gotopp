namespace GotoPP;

internal sealed class GotoModuleTypeDefinition(string moduleName,string name,Func<GotoModuleCallContext,IReadOnlyList<object?>,object?> constructor)
{
    public string ModuleName { get; }=moduleName;
    public string Name { get; }=name;
    public Func<GotoModuleCallContext,IReadOnlyList<object?>,object?> Constructor { get; }=constructor;
    public Dictionary<string,Func<GotoModuleCallContext,object,IReadOnlyList<object?>,object?>> Methods { get; }=new(StringComparer.Ordinal);
}
