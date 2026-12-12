namespace GotoPP;

/// <summary>A hash table with string keys and dynamic GOTO++ values.</summary>
public sealed class Colonie : Dictionary<string, object?>
{
    public Colonie() : base(StringComparer.Ordinal) { }
}
