using System.Globalization;
using System.Text.RegularExpressions;

namespace GotoPP;

/// <summary>Context supplied to host-registered GOTO++ functions.</summary>
public sealed class BuiltinCallContext
{
    private readonly Func<object?> readLastValue;
    private readonly Action<bool> setCursorVisible;
    private readonly Func<int> readCallDepth;
    private readonly Action<int> requestGoto;
    private readonly Action<string> executeSource;
    private readonly Action<object?,object?,bool> insertArrayElement;
    internal BuiltinCallContext(TextWriter output,TextReader input,Func<object?> readLastValue,Action<bool> setCursorVisible,Func<int> readCallDepth,Action<int> requestGoto,Action<string> executeSource,Action<object?,object?,bool> insertArrayElement){Output=output;Input=input;this.readLastValue=readLastValue;this.setCursorVisible=setCursorVisible;this.readCallDepth=readCallDepth;this.requestGoto=requestGoto;this.executeSource=executeSource;this.insertArrayElement=insertArrayElement;}
    public TextWriter Output { get; }
    public TextReader Input { get; }
    public object? LastValue=>readLastValue();
    public int CallDepth=>readCallDepth();
    internal void Goto(int target)=>requestGoto(target);
    internal void ExecuteSource(string source)=>executeSource(source);
    internal void InsertArrayElement(object? array,object? value,bool atBeginning)=>insertArrayElement(array,value,atBeginning);
    internal Match? LastRegexMatch { get; set; }
    public void Write(string text)=>Output.Write(text);
    internal void SetCursorVisible(bool visible)=>setCursorVisible(visible);
    public string FormatValue(object? value)=>value switch
    {
        CharacterValue character=>character.Value.ToString(),
        ChanceValue chance=>chance.Value.ToString("F6",CultureInfo.InvariantCulture),
        ReferenceValue reference=>reference.Description,
        RecordValue record=>record.TypeName,
        ClrObjectInstance clr=>Convert.ToString(clr.Instance,CultureInfo.InvariantCulture)??"",
        _=>Convert.ToString(value,CultureInfo.InvariantCulture)??""
    };
}

/// <summary>A case-sensitive, extensible catalog of callable native functions.</summary>
public sealed class BuiltinFunctionRegistry
{
    private readonly Dictionary<string,Func<BuiltinCallContext,IReadOnlyList<object?>,object?>> functions=new(StringComparer.Ordinal);

    /// <summary>Names currently registered in this catalog, for editor tooling and host integrations.</summary>
    public IReadOnlyCollection<string> Names => functions.Keys.ToArray();

    /// <summary>Registers a native function. Arguments arrive in value-stack consumption order (last source argument first). Registering an existing name replaces it.</summary>
    public void Register(string name,Func<BuiltinCallContext,IReadOnlyList<object?>,object?> function)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(function);
        functions[name]=function;
    }

    internal bool TryInvoke(string name,BuiltinCallContext context,IReadOnlyList<object?> arguments,out object? result)
    {
        if(!functions.TryGetValue(name,out var function)){result=null;return false;}
        result=function(context,arguments);return true;
    }

    /// <summary>Creates the standard catalog. Call Register to add or replace functions.</summary>
    public static BuiltinFunctionRegistry CreateDefault()
    {
        var registry=new BuiltinFunctionRegistry();
        registry.Register("ENTREUNNOMBRE",(context,args)=>
        {
            if(args.Count!=0)throw new ArgumentException("ENTREUNNOMBRE expects no arguments");
            return (double)StandardFunctions.ParseIntegerPrefix(context.Input.ReadLine()??string.Empty);
        });
        registry.Register("MontrerCurseur",(context,args)=>
        {
            if(args.Count!=1)throw new ArgumentException("MontrerCurseur expects one argument");
            context.SetCursorVisible(ToInt(args[0])!=0);return null;
        });
        registry.Register("tab",(_,args)=>args.Reverse().ToList());
        registry.Register("BOITEAPINGOUINS",(_,args)=>args.Reverse().ToList());
        registry.Register("PremierPingouin",(_,args)=>
        {
            if(args.Count!=1)throw new ArgumentException("PremierPingouin expects one array or hash table reference");
            object? container=args[0];while(container is ReferenceValue reference)container=reference.Read();
            return container switch
            {
                List<object?> array=>FirstArrayReference(array),
                Dictionary<string,object?> table=>FirstHashReference(table),
                _=>new ReferenceValue(()=>0d,_=>throw new Exception("invalid first element reference"),"invalid reference",()=>false)
            };
        });
        registry.Register("BigCrunch",(_,args)=>
        {
            if(args.Count!=1)throw new ArgumentException("BigCrunch expects one task reference");
            object? task=args[0];while(task is ReferenceValue reference)task=reference.Read();
            if(task is not ParallelTaskValue handle)throw new ArgumentException("BigCrunch expects a task returned by GOTOUNIVERSPARALLELEouizzz");
            handle.Wait();return null;
        });
        registry.Register("OUQUILESTLETEXTE",(context,args)=>
        {
            if(args.Count!=2)throw new ArgumentException("OUQUILESTLETEXTE expects text and pattern");
            string text=ToText(args[1]);var match=ToRegex(args[0]).Match(text);context.LastRegexMatch=match.Success?match:null;return match.Success?(double)(match.Index+1):0d;
        });
        registry.Register("bananasplit",(_,args)=>
        {
            if(args.Count!=2)throw new ArgumentException("bananasplit expects text and pattern");
            return ToRegex(args[0]).Split(ToText(args[1])).Cast<object?>().ToList();
        });
        registry.Register("GOTOPRINT",(context,args)=>
        {
            var value=context.LastValue is ReferenceValue reference?reference.Read():0d;
            context.Write(context.FormatValue(value));
            context.Output.WriteLine();
            return value;
        });
        registry.Register("GOTOPRINTDUTEXTE",(context,args)=>
        {
            foreach(var argument in args)
            {
                // The native printer consumes a reference argument as its value.
                // Explicit # operators are still needed to follow stored references.
                var value=argument is ReferenceValue reference?reference.Read():argument;
                context.Write(context.FormatValue(value));
            }
            return args.Count==0?null:args[^1];
        });
        StandardFunctions.Register(registry);
        return registry;
    }

    private static Regex ToRegex(object? value)=>value is RegexValue expression?expression.Compiled:new Regex(ToText(value));
    private static int ToInt(object? value)=>Convert.ToInt32(value is ChanceValue chance?chance.Value:value,CultureInfo.InvariantCulture);
    private static string ToText(object? value)=>value switch{string text=>text,CharacterValue character=>character.Value.ToString(),ChanceValue chance=>chance.Value.ToString("F6",CultureInfo.InvariantCulture),_=>Convert.ToString(value,CultureInfo.InvariantCulture)??""};
    private static ReferenceValue FirstArrayReference(List<object?> array)=>ArrayReference(array,0);
    private static ReferenceValue ArrayReference(List<object?> array,int index)=>new(()=>index>=0&&index<array.Count?array[index]:0d,value=>{if(index<0||index>=array.Count)throw new Exception("invalid array reference");array[index]=value;},$"array index {index}",()=>index>=0&&index<array.Count,advance:offset=>ArrayReference(array,index+offset));
    private static ReferenceValue FirstHashReference(Dictionary<string,object?> table)=>HashReference(table,0);
    private static ReferenceValue HashReference(Dictionary<string,object?> table,int index)
    {
        string? KeyAt(){var keys=table.Keys.ToList();return index>=0&&index<keys.Count?keys[index]:null;}
        string? key=KeyAt();return new ReferenceValue(()=>{var current=KeyAt();return current is not null?table.GetValueOrDefault(current):0d;},value=>{var current=KeyAt()??throw new Exception("invalid hash reference");table[current]=value;},$"hash key {key}",()=>KeyAt() is not null,key,offset=>HashReference(table,index+offset));
    }
}
