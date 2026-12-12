namespace GotoPP;

// Facade for the stages: scanning -> parsing -> bytecode emission -> linking.
public static class Compiler
{
    public static CompiledProgram CompileFile(string path,GotoModuleRegistry? modules=null,int? initialGuruLevel=null,string? projectPath=null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var source=GotoSourceLoader.LoadWithNamespaces(Path.GetFullPath(path),initialGuruLevel??1,projectPath);
        return Compile(source,modules,initialGuruLevel??1);
    }

    public static CompiledProgram Compile(string source,GotoModuleRegistry? modules=null,int initialGuruLevel=1)
        =>Compile(new LoadedGotoSource(source,Enumerable.Repeat("",Math.Max(1,source.Count(character=>character=='\n')+1)).ToArray()),modules,initialGuruLevel);

    internal static CompiledProgram Compile(LoadedGotoSource source,GotoModuleRegistry? modules,int initialGuruLevel)
    {
        modules??=new GotoModuleRegistry();
        var tokens=new Lexer(source.Text).Scan();
        var syntax=new Parser(tokens,modules?.TypeNames,source.NamespaceForLine,initialGuruLevel).Parse();
        var semantic=new SemanticAnalyzer();semantic.Analyze(syntax,modules);
        var symbolicCode=new BytecodeEmitter(semantic.ResolvedMethods,semantic.ResolvedUserCalls).Emit(syntax);
        return new Linker().Link(symbolicCode);
    }
}
