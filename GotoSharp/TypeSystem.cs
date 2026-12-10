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

internal sealed class StaticTypeRegistry
{
    private readonly Dictionary<string, StaticTypeSymbol> types = new(StringComparer.Ordinal);

    public StaticTypeRegistry()
    {
        Register("pingouin", StaticTypeKind.Dynamic);
        foreach (var (name,type) in new (string,Type)[] { ("entier",typeof(int)),("booleen",typeof(bool)),("chaine",typeof(string)),("caractere",typeof(char)),("chances",typeof(double)) })
            Register(name, StaticTypeKind.Scalar, clrType:type);
    }

    public StaticTypeSymbol Register(string name, StaticTypeKind kind, string? baseTypeName = null, Type? clrType = null)
    {
        var symbol = new StaticTypeSymbol(name, kind, baseTypeName, clrType);
        if (!types.TryAdd(name, symbol)) throw new InvalidOperationException($"duplicate type symbol {name}");
        return symbol;
    }

    public bool TryGet(string name, out StaticTypeSymbol symbol) => types.TryGetValue(name, out symbol!);

    public bool CanAssign(string target, string value)
        =>CanAssign(target,value,new HashSet<(string Target,string Value)>());

    private bool CanAssign(string target,string value,HashSet<(string Target,string Value)> visited)
    {
        if (target == value) return true;
        if(!visited.Add((target,value)))return false;
        if (TryGet(target,out var targetType)&&TryGet(value,out var valueType)&&targetType.ClrType is not null&&valueType.ClrType is not null&&targetType.ClrType.IsAssignableFrom(valueType.ClrType))return true;
        if(targetType is not null&&targetType.Kind==StaticTypeKind.GotoInterface)
            foreach(var operand in targetType.InterfaceOperands)
                if(CanAssign(operand,value,visited))return true;
        string? current = value;
        while (current is not null && TryGet(current, out var symbol))
        {
            current = symbol.BaseTypeName;
            if (current == target) return true;
            if(current is not null&&TryGet(current,out var baseType)&&baseType.Kind==StaticTypeKind.GotoInterface&&CanAssign(target,current,visited))return true;
        }
        return false;
    }

    public static StaticTypeRegistry FromProgram(ParsedProgram program, IReadOnlyDictionary<string, int>? functionParameterCounts = null, GotoModuleRegistry? modules = null)
    {
        var registry = new StaticTypeRegistry();
        foreach (var declaration in program.Statements.OfType<TypeDeclarationStatement>())
        {
            var type = registry.Register(declaration.QualifiedName, StaticTypeKind.GotoRecord, declaration.BaseTypeName);
            foreach (var field in declaration.Fields)
                type.Properties.Add(field.Name, new StaticPropertySymbol(field.Name, field.TypeName ?? "pingouin", Visibility: field.Visibility, DeclaringTypeName: field.DeclaringTypeName ?? declaration.QualifiedName));
            foreach (var method in declaration.Methods)
            {
                string label = $"__method_{declaration.QualifiedName}_{method.Name}";
                IReadOnlySet<int> arities = functionParameterCounts is not null && functionParameterCounts.TryGetValue(label, out int count) ? new HashSet<int> { count } : new HashSet<int>();
                type.Methods.Add(method.Name, new StaticMethodSymbol(method.Name, [], arities));
            }
        }
        foreach(var declaration in program.Statements.OfType<TypeUnionDeclarationStatement>())
            registry.Register(declaration.QualifiedName,StaticTypeKind.GotoInterface);
        if (modules is not null)
        {
            var clrTypes=modules.ClrTypes.ToArray();
            foreach (var (name, clrType) in clrTypes)
            {
                if(registry.TryGet(name,out var existing))
                {
                    if(existing.ClrType!=clrType)throw new InvalidOperationException($"type {name} has conflicting CLR mappings");
                }
                else registry.Register(name, clrType.IsValueType ? StaticTypeKind.ClrStruct : StaticTypeKind.ClrClass, clrType: clrType);
            }
            foreach (var (name, clrType) in clrTypes)
            {
                var type=registry.types[name];
                const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance;
                foreach (var property in clrType.GetProperties(flags).Where(property => property.GetIndexParameters().Length == 0 && property.GetMethod is not null))
                    type.Properties.TryAdd(property.Name, new StaticPropertySymbol(property.Name, registry.GotoTypeName(property.PropertyType),property.SetMethod is not null));
                foreach (var field in clrType.GetFields(flags))
                    type.Properties.TryAdd(field.Name, new StaticPropertySymbol(field.Name, registry.GotoTypeName(field.FieldType),!field.IsInitOnly&&!field.IsLiteral));
                foreach (var group in clrType.GetMethods(flags).Where(method => !method.IsSpecialName && !method.ContainsGenericParameters && method.DeclaringType != typeof(object) && method.GetParameters().All(parameter => !parameter.ParameterType.IsByRef && !parameter.IsOut)).GroupBy(method => method.Name, StringComparer.Ordinal))
                {
                    var signatures=group.Select(method=>method.GetParameters().Select(parameter=>parameter.ParameterType).ToArray()).ToArray();
                    type.Methods.Add(group.Key, new StaticMethodSymbol(group.Key,signatures,signatures.Select(signature=>signature.Length).ToHashSet()));
                }
            }
        }
        foreach(var declaration in program.Statements.OfType<TypeUnionDeclarationStatement>())
        {
            var contract=registry.types[declaration.QualifiedName];
            contract.InterfaceOperands.Add(declaration.LeftType);
            contract.InterfaceOperands.Add(declaration.RightType);
            var left=registry.types[declaration.LeftType];var right=registry.types[declaration.RightType];
            foreach(var (name,leftProperty) in left.Properties)
                if(leftProperty.Visibility==PropertyVisibility.Public&&right.Properties.TryGetValue(name,out var rightProperty)&&rightProperty.Visibility==PropertyVisibility.Public&&leftProperty.TypeName==rightProperty.TypeName)
                    contract.Properties.Add(name,new StaticPropertySymbol(name,leftProperty.TypeName,leftProperty.IsWritable&&rightProperty.IsWritable));
            foreach(var (name,leftMethod) in left.Methods)
                if(right.Methods.TryGetValue(name,out var rightMethod))
                {
                    IReadOnlySet<int> arities=leftMethod.ParameterCounts.Count>0&&rightMethod.ParameterCounts.Count>0
                        ?leftMethod.ParameterCounts.Intersect(rightMethod.ParameterCounts).ToHashSet()
                        :new HashSet<int>();
                    if(leftMethod.ParameterCounts.Count>0&&rightMethod.ParameterCounts.Count>0&&arities.Count==0)continue;
                    Type[][] signatures=leftMethod.ClrParameterTypes
                        .Where(leftSignature=>rightMethod.ClrParameterTypes.Any(rightSignature=>leftSignature.SequenceEqual(rightSignature)))
                        .ToArray();
                    contract.Methods.Add(name,new StaticMethodSymbol(name,signatures,arities));
                }
        }
        return registry;
    }

    private string GotoTypeName(Type type)
    {
        if (type == typeof(string) || type == typeof(char)) return "chaine";
        if (type == typeof(float) || type == typeof(double) || type == typeof(decimal)) return "chances";
        if (type == typeof(bool)) return "booleen";
        if (type.IsPrimitive || type == typeof(System.Numerics.BigInteger)) return "entier";
        var known=types.Values.FirstOrDefault(symbol=>symbol.ClrType==type);
        if(known is not null)return known.Name;
        return "pingouin";
    }
}
