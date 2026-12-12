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
        BebePingouin reference=>reference.Description,
        RecordValue record=>record.TypeName,
        ClrObjectInstance clr=>Convert.ToString(clr.Instance,CultureInfo.InvariantCulture)??"",
        _=>Convert.ToString(value,CultureInfo.InvariantCulture)??""
    };
}
