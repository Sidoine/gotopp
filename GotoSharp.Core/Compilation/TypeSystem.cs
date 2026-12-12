namespace GotoPP;

internal enum StaticTypeKind
{
    Dynamic,
    Scalar,
    GotoRecord,
    GotoInterface,
    ClrClass,
    ClrStruct,
    Array
}

internal sealed record StaticPropertySymbol(string Name, string TypeName, bool IsWritable = true, PropertyVisibility Visibility = PropertyVisibility.Public, string? DeclaringTypeName = null);
internal sealed record StaticMethodSymbol(string Name, IReadOnlyList<Type[]> ClrParameterTypes, IReadOnlySet<int> ParameterCounts);
