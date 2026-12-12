namespace GotoPP;

/// <summary>A managed module object that can be stored in a GOTO++ variable.</summary>
public sealed class GotoModuleInstance
{
    internal GotoModuleInstance(string typeName,object instance){TypeName=typeName;Instance=instance;}
    public string TypeName { get; }
    internal object Instance { get; }
}
