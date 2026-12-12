namespace GotoPP;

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
