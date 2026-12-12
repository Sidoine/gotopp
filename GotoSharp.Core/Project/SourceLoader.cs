using System.Text;
using System.Text.RegularExpressions;

namespace GotoPP;

// Expands source libraries in place, matching GOTOBIBLIOTHEQUE's include-once behavior.

internal sealed record LoadedGotoSource(string Text,IReadOnlyList<string> NamespacesByLine)
{
    public string NamespaceForLine(int line)=>line>0&&line<=NamespacesByLine.Count?NamespacesByLine[line-1]:"";
}
