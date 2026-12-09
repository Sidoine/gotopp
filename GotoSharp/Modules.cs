using System.Reflection;
using System.Runtime.Loader;

namespace GotoPP;

/// <summary>Contract implemented by a managed GOTO++ extension assembly.</summary>
public interface IGotoModule
{
    string Name { get; }
    void Register(GotoModuleBuilder module);
}

/// <summary>Registry of managed extensions which can be activated by GOTOMODULE.</summary>
public sealed class GotoModuleRegistry
{
    private readonly Dictionary<string,GotoModuleDefinition> modules=new(StringComparer.Ordinal);
    private readonly Dictionary<string,GotoModuleTypeDefinition> types=new(StringComparer.Ordinal);
    public IEnumerable<string> TypeNames=>types.Keys;

    public GotoModuleRegistry()=>BuiltinModules.Register(this);

    public void Register(IGotoModule module)
    {
        ArgumentNullException.ThrowIfNull(module);
        Register(module.Name,module.Register);
    }

    /// <summary>Loads all public module implementations found in a directory of .NET assemblies.</summary>
    public void LoadAssembliesFromDirectory(string directory)
    {
        if(!Directory.Exists(directory))return;
        foreach(var path in Directory.EnumerateFiles(directory,"*.dll",SearchOption.TopDirectoryOnly).Order(StringComparer.OrdinalIgnoreCase))
        {
            var assembly=AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(path));
            foreach(var type in assembly.GetTypes().Where(type=>!type.IsAbstract&&!type.IsInterface&&typeof(IGotoModule).IsAssignableFrom(type)))
                if(Activator.CreateInstance(type) is IGotoModule module)Register(module);
        }
    }

    /// <summary>Registers a module and the functions and troupeau types it contributes.</summary>
    public void Register(string name,Action<GotoModuleBuilder> configure)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(configure);
        if(modules.ContainsKey(name))throw new ArgumentException($"module {name} is already registered",nameof(name));
        var definition=new GotoModuleDefinition(name);
        configure(new GotoModuleBuilder(definition));
        foreach(var type in definition.Types.Values)
            if(types.ContainsKey(type.Name))throw new ArgumentException($"module type {type.Name} is already registered",nameof(name));
        modules.Add(name,definition);
        foreach(var type in definition.Types.Values)types.Add(type.Name,type);
    }

    internal bool TryGetModule(string name,out GotoModuleDefinition definition)=>modules.TryGetValue(name,out definition!);
    internal bool TryGetType(string name,out GotoModuleTypeDefinition definition)=>types.TryGetValue(name,out definition!);
    internal bool TryInvokeFunction(string moduleName,string functionName,GotoModuleCallContext context,IReadOnlyList<object?> args,out object? result)
    {
        if(modules.TryGetValue(moduleName,out var module)&&module.Functions.TryGetValue(functionName,out var function))
        {result=function(context,args);return true;}
        result=null;return false;
    }
}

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
        if(!definition.Types.TryAdd(name,new GotoModuleTypeDefinition(definition.Name,name,constructor)))throw new ArgumentException($"type {name} is already registered in module {definition.Name}",nameof(name));
    }
    /// <summary>Registers an instance method. Arguments use the legacy stack-consumption order.</summary>
    public void RegisterMethod(string typeName,string name,Func<GotoModuleCallContext,object,IReadOnlyList<object?>,object?> method)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);ArgumentNullException.ThrowIfNull(method);
        if(!definition.Types.TryGetValue(typeName,out var type))throw new ArgumentException($"register type {typeName} before its methods",nameof(typeName));
        if(!type.Methods.TryAdd(name,method))throw new ArgumentException($"method {name} is already registered on {typeName}",nameof(name));
    }
}

/// <summary>Runtime helpers passed to a module function or method.</summary>
public sealed class GotoModuleCallContext
{
    internal GotoModuleCallContext(TextWriter output){Output=output;}
    public TextWriter Output { get; }
    public void Write(string text)=>Output.Write(text);
    public GotoModuleInstance CreateInstance(string typeName,object instance)=>new(typeName,instance);
}

/// <summary>A managed module object that can be stored in a GOTO++ variable.</summary>
public sealed class GotoModuleInstance
{
    internal GotoModuleInstance(string typeName,object instance){TypeName=typeName;Instance=instance;}
    public string TypeName { get; }
    internal object Instance { get; }
}

internal sealed class GotoModuleDefinition(string name)
{
    public string Name { get; }=name;
    public Dictionary<string,Func<GotoModuleCallContext,IReadOnlyList<object?>,object?>> Functions { get; }=new(StringComparer.Ordinal);
    public Dictionary<string,GotoModuleTypeDefinition> Types { get; }=new(StringComparer.Ordinal);
}
internal sealed class GotoModuleTypeDefinition(string moduleName,string name,Func<GotoModuleCallContext,IReadOnlyList<object?>,object?> constructor)
{
    public string ModuleName { get; }=moduleName;
    public string Name { get; }=name;
    public Func<GotoModuleCallContext,IReadOnlyList<object?>,object?> Constructor { get; }=constructor;
    public Dictionary<string,Func<GotoModuleCallContext,object,IReadOnlyList<object?>,object?>> Methods { get; }=new(StringComparer.Ordinal);
}
