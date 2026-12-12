namespace GotoPP;

internal sealed class RegexValue(string pattern,bool global=false)
{
    public string Pattern { get; }=pattern;
    public bool Global { get; }=global;
    public System.Text.RegularExpressions.Regex Compiled { get; }=new(pattern);
}
