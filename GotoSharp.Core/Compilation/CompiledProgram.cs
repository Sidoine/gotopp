namespace GotoPP;

public sealed class CompiledProgram
{
    internal CompiledProgram(List<Instruction> instructions, Dictionary<int,FunctionInfo>? functions=null)
    {
        Instructions=instructions;Functions=functions??new();
    }
    internal IReadOnlyList<Instruction> Instructions { get; }
    internal IReadOnlyDictionary<int,FunctionInfo> Functions { get; }
    internal IReadOnlyDictionary<string,RecordTypeInfo> RecordTypes { get; set; }=new Dictionary<string,RecordTypeInfo>(StringComparer.Ordinal);
    public IReadOnlyCollection<string> GotoTypeNames => RecordTypes.Keys.ToArray();
    internal IReadOnlyDictionary<string,int> LabelTargets { get; set; }=new Dictionary<string,int>(StringComparer.Ordinal);
}
