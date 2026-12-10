namespace GotoPP;

// Small, inspectable instruction set. The compiler owns parsing/linking; the VM
// knows only these instructions and the language's value stack.
internal enum OpCode { Constant, Load, LoadType, LoadIndex, LoadMember, LoadThis, ReferenceVariable, ReferenceIndex, ReferenceMember, Dereference, ReferenceKey, NewBaby, NewRecord, NewAnonymousTroupeau, NewClrObject, NewTypedArray, ZapRecord, LoadModule, Duplicate, IsReferenceValid, Exists, LastValue, ParameterCount, Length, ToInteger, ToNumber, ToChance, ToCharacter, Store, StoreLocal, StoreClr, StoreReference, StoreIndex, StoreMember, Add, SuperPlus, Subtract, Multiply, Divide, Modulo, Negate, Compare, BitwiseAnd, BitwiseOr, ShiftLeft, ShiftRight, LogicalNot, LogicalAnd, LogicalOr, ToBoolean, Concat, Call, CallMethod, CallUser, Return, Pop, SecondaryPush, SecondaryPushAll, SecondaryPop, SecondaryPopAll, SecondaryPeek, SecondaryPeekAll, SetErrorHandler, RandomJump, SpawnTask, FinishTask, Jump, JumpIfFalse, SkipByChance, LabelMark, FunctionMetadata, TypeMetadata, Stop }
internal sealed record Instruction(OpCode Op, object? Operand = null, int Line = 0);
internal sealed record CallSite(string Name, int ArgumentCount);
internal sealed record MethodCallSite(string Name,int ArgumentCount);
internal sealed record ClrObjectCreationSite(string TypeName,int ArgumentCount);
internal sealed record ClrVariableStoreSite(string Name,string TypeName,bool IsLocal);
internal sealed record ZapInfo(string TypeName,string VariableName);
internal sealed record ChanceSkipSite(int Percent,string Label);
internal sealed record ResolvedChanceSkip(int Percent,int Target);
internal sealed record RandomJumpSite(IReadOnlyList<(string? Label,bool Dynamic)> Targets,bool Returnable);
internal sealed record ResolvedRandomJumpSite(IReadOnlyList<int?> Targets,bool Returnable);
internal sealed class ParallelTaskValue(Task task){public void Wait()=>task.GetAwaiter().GetResult();public bool IsCompleted=>task.IsCompleted;}
internal sealed record CharacterValue(char Value);
internal sealed record ChanceValue(double Value);
internal sealed record UserCallSite(string Name, int ArgumentCount);
internal sealed record ResolvedUserCall(int Target, int ArgumentCount);
internal sealed record FunctionInfo(string Name, IReadOnlyList<string> Parameters,string? ThisType=null,bool IsGivre=false);
internal sealed record ResolvedMachineReference(int Target);

internal sealed class ReferenceValue(Func<object?> read,Action<object?> write,string description,Func<bool>? isValid=null,object? key=null,Func<int,ReferenceValue>? advance=null)
{
    public object? Read()=>read();
    public void Write(object? value)=>write(value);
    public string Description { get; }=description;
    public bool IsValid=>isValid?.Invoke()??true;
    public object? Key { get; }=key;
    public bool CanAdvance=>advance is not null;
    public ReferenceValue Advance(int offset)=>advance?.Invoke(offset)??throw new Exception("reference cannot be advanced");
}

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

/// <summary>A hash table with string keys and dynamic GOTO++ values.</summary>
public sealed class Colonie : Dictionary<string, object?>
{
    public Colonie() : base(StringComparer.Ordinal) { }
}

/// <summary>A reference to an instruction sequence in a compiled GOTO++ program.</summary>
public sealed class MachineApingouin
{
    public MachineApingouin() { }

    internal MachineApingouin(CompiledProgram program, int entryPoint)
    {
        Program = program;
        EntryPoint = entryPoint;
        Name = program.LabelTargets.FirstOrDefault(pair => pair.Value == entryPoint).Key;
    }

    internal CompiledProgram? Program { get; }
    public int EntryPoint { get; }
    public string? Name { get; }
    public int InstructionCount => Program?.Instructions.Count ?? 0;
}
