namespace GotoPP;

/// <summary>Runtime helpers passed to a module function or method.</summary>
public sealed class GotoModuleCallContext
{
    internal GotoModuleCallContext(TextWriter output){Output=output;}
    public TextWriter Output { get; }
    public void Write(string text)=>Output.Write(text);
    public GotoModuleInstance CreateInstance(string typeName,object instance)=>new(typeName,instance);
}
