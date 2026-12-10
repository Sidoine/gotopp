namespace GotoPP;

// Stage 4: resolve symbolic branches after all label addresses are known.
internal sealed class Linker
{
    public CompiledProgram Link(IReadOnlyList<Instruction> input)
    {
        var labels=new Dictionary<string,int>(StringComparer.Ordinal);
        var functions=new Dictionary<int,FunctionInfo>();
        var recordTypes=new Dictionary<string,RecordTypeInfo>(StringComparer.Ordinal);
        foreach(var instruction in input)
            if(instruction.Op==OpCode.TypeMetadata)
            {
                var type=(RecordTypeInfo)instruction.Operand!;
                if(!recordTypes.TryAdd(type.Name,type))throw new Exception($"line {instruction.Line}: duplicate troupeau type {type.Name}");
            }
        for(int i=0;i<input.Count;i++)
            if(input[i].Op==OpCode.LabelMark)
            {
                if(!labels.TryAdd((string)input[i].Operand!,i))throw new Exception($"line {input[i].Line}: duplicate label {input[i].Operand}");
                if(i+1<input.Count&&input[i+1].Op==OpCode.FunctionMetadata)functions[i]=(FunctionInfo)input[i+1].Operand!;
            }

        var output=new List<Instruction>(input.Count);
        foreach(var instruction in input)
        {
            if(instruction.Op==OpCode.Constant&&instruction.Operand is LabelReference machineReference)
            {
                if(!labels.TryGetValue(machineReference.Name,out int target))throw new Exception($"line {instruction.Line}: undefined label %{machineReference.Name}");
                output.Add(instruction with { Operand=new ResolvedMachineReference(target) });
            }
            else if(instruction.Operand is LabelReference reference)
            {
                if(!labels.TryGetValue(reference.Name,out int target)) throw new Exception($"line {instruction.Line}: undefined label %{reference.Name}");
                output.Add(instruction with { Operand=target });
            }
            else if(instruction.Operand is UserCallSite call)
            {
                if(!labels.TryGetValue(call.Name,out int target))throw new Exception($"line {instruction.Line}: undefined function %{call.Name}");
                output.Add(instruction with { Operand=new ResolvedUserCall(target,call.ArgumentCount) });
            }
            else if(instruction.Operand is ChanceSkipSite chance)
            {
                if(!labels.TryGetValue(chance.Label,out int target))throw new Exception($"line {instruction.Line}: undefined label {chance.Label}");
                output.Add(instruction with { Operand=new ResolvedChanceSkip(chance.Percent,target) });
            }
            else if(instruction.Operand is RandomJumpSite random)
            {
                var targets=random.Targets.Select(target=>
                {
                    if(target.Dynamic)return (int?)null;
                    if(!labels.TryGetValue(target.Label!,out int address))throw new Exception($"line {instruction.Line}: undefined random-jump target {target.Label}");
                    return (int?)address;
                }).ToList();
                output.Add(instruction with {Operand=new ResolvedRandomJumpSite(targets,random.Returnable)});
            }
            else output.Add(instruction);
        }
        return new CompiledProgram(output,functions){RecordTypes=recordTypes,LabelTargets=labels};
    }
}
