using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace GotoPP;

public sealed record GotoEditorToken(string Kind, string Text, int Line, int Start, int Length);
public sealed record GotoDiagnostic(int Line, int Start, int Length, string Message);
public sealed record GotoCompletion(string Label, string Detail);
public sealed record GotoLanguageAnalysis(IReadOnlyList<GotoEditorToken> Tokens, IReadOnlyList<GotoDiagnostic> Diagnostics);
