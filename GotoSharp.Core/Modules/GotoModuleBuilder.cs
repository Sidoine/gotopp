namespace GotoPP;

/// <summary>Builder supplied to a managed module while it registers its API.</summary>
public sealed class GotoModuleBuilder
{
    private readonly GotoModuleDefinition definition;
    internal GotoModuleBuilder(GotoModuleDefinition definition)=>this.definition=definition;
    /// <summary>Registers a global function. Arguments use the legacy stack-consumption order (last source argument first).</summary>
    public void RegisterFunction(string name,Func<GotoModuleCallContext,IReadOnlyList<object?>,object?> function)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);ArgumentNullException.ThrowIfNull(function);
        if(!definition.Functions.TryAdd(name,function))throw new ArgumentException($"function {name} is already registered in module {definition.Name}",nameof(name));
    }
    public void RegisterType(string name,Func<GotoModuleCallContext,IReadOnlyList<object?>,object?> constructor)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);ArgumentNullException.ThrowIfNull(constructor);
        if(definition.ClrTypes.ContainsKey(name)||!definition.Types.TryAdd(name,new GotoModuleTypeDefinition(definition.Name,name,constructor)))throw new ArgumentException($"type {name} is already registered in module {definition.Name}",nameof(name));
    }
    /// <summary>Registers a CLR class, struct, or interface in the type namespace of this extension module.</summary>
    public void RegisterClrType<T>(string? name=null)=>RegisterClrType(typeof(T),name);
    /// <summary>Registers a CLR class, struct, or interface in the type namespace of this extension module.</summary>
    public void RegisterClrType(Type type,string? name=null)
    {
        ArgumentNullException.ThrowIfNull(type);
        if(type.ContainsGenericParameters)throw new ArgumentException($"CLR type {type} must be closed",nameof(type));
        name??=type.Name;ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var names=new[]{name,type.FullName}.OfType<string>().Distinct(StringComparer.Ordinal).ToArray();
        if(names.Any(candidate=>definition.Types.ContainsKey(candidate)||definition.ClrTypes.TryGetValue(candidate,out var existing)&&existing!=type))throw new ArgumentException($"type {name} is already registered in module {definition.Name}",nameof(name));
        foreach(var candidate in names)definition.ClrTypes.TryAdd(candidate,type);
    }
    /// <summary>Registers an instance method. Arguments use the legacy stack-consumption order.</summary>
    public void RegisterMethod(string typeName,string name,Func<GotoModuleCallContext,object,IReadOnlyList<object?>,object?> method)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);ArgumentNullException.ThrowIfNull(method);
        if(!definition.Types.TryGetValue(typeName,out var type))throw new ArgumentException($"register type {typeName} before its methods",nameof(typeName));
        if(!type.Methods.TryAdd(name,method))throw new ArgumentException($"method {name} is already registered on {typeName}",nameof(name));
    }
}
