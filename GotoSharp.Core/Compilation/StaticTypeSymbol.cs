namespace GotoPP;

/// <summary>One symbol table for language, GOTO++ and host-provided types.</summary>
internal sealed class StaticTypeSymbol(string name, StaticTypeKind kind, string? baseTypeName = null, Type? clrType = null)
{
    public string Name { get; } = name;
    public StaticTypeKind Kind { get; } = kind;
    public string? BaseTypeName { get; } = baseTypeName;
    public Type? ClrType { get; } = clrType;
    public Dictionary<string, StaticPropertySymbol> Properties { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, StaticMethodSymbol> Methods { get; } = new(StringComparer.Ordinal);
    public List<string> InterfaceOperands { get; } = [];
}
