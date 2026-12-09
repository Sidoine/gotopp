namespace GotoPP;

// Facade for the stages: scanning -> parsing -> bytecode emission -> linking.
public static class Compiler
{
    public static CompiledProgram CompileFile(string path,GotoModuleRegistry? modules=null,int? initialGuruLevel=null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        string source=GotoSourceLoader.Load(Path.GetFullPath(path),initialGuruLevel??1);
        if(initialGuruLevel is int guruLevel)source=$"niveaugourou {guruLevel}\n"+source;
        return Compile(source,modules);
    }

    public static CompiledProgram Compile(string source,GotoModuleRegistry? modules=null)
    {
        var tokens=new Lexer(source).Scan();
        var syntax=new Parser(tokens,modules?.TypeNames).Parse();
        var symbolicCode=new BytecodeEmitter().Emit(syntax);
        return new Linker().Link(symbolicCode);
    }
}
