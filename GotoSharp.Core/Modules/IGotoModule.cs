namespace GotoPP;

/// <summary>Contract implemented by a managed GOTO++ extension assembly.</summary>
public interface IGotoModule
{
    string Name { get; }
    void Register(GotoModuleBuilder module);
}
