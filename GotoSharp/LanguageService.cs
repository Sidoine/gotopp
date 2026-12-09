using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace GotoPP;

/// <summary>Editor-facing lexical, diagnostic, and completion services shared by tools.</summary>
public static class GotoLanguageService
{
    private static readonly HashSet<string> Keywords = new(StringComparer.OrdinalIgnoreCase)
    {
        "AC", "ASV", "BLOC", "FINBLOC", "TantQue", "FinTantQue", "Si", "Alors", "Sinon", "FinSi",
        "Pour", "FinPour", "Choix", "FinChoix", "troupeau", "fintroupeau", "GOTOFIN", "GOTOMODULE",
        "GOTOCHARGEMODULE", "GOTOGOTO", "GOTOCHEPA", "REGOTO", "RETOUR", "niveaugourou", "pastrespermissif",
        "encasderreurGOTO", "entier", "chaine", "chances", "caractere", "pingouin", "bush", "zap", "enentier",
        "et", "ou", "non", "inf", "sup", "diff", "eg", "infeg", "supeg", "default", "défaut"
    };

    private static readonly string[] Builtins = BuiltinFunctionRegistry.CreateDefault().Names.ToArray();

    public static IReadOnlyList<GotoEditorToken> Tokenize(string source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return new Lexer(source, includeComments: true).Scan()
            .Where(token => token.Kind is not (TokenKind.NewLine or TokenKind.End))
            .Select(token => new GotoEditorToken(Classify(token), token.Text, token.Line, token.Start, token.Length))
            .ToArray();
    }

    public static GotoLanguageAnalysis Analyze(string source, int guruLevel = 3)
    {
        ArgumentNullException.ThrowIfNull(source);
        IReadOnlyList<GotoEditorToken> tokens;
        try { tokens = Tokenize(source); }
        catch (Exception exception) { return new([], [ToDiagnostic(source, exception.Message)]); }

        try { Compiler.Compile($"niveaugourou {Math.Clamp(guruLevel, 0, 3)}\n" + source); }
        catch (Exception exception) { return new(tokens, [ToDiagnostic(source, exception.Message)]); }
        return new(tokens, []);
    }

    public static IReadOnlyList<GotoCompletion> Complete(string source, int offset)
    {
        ArgumentNullException.ThrowIfNull(source);
        offset = Math.Clamp(offset, 0, source.Length);
        int start = offset;
        while (start > 0 && (char.IsLetterOrDigit(source[start - 1]) || source[start - 1] == '_')) start--;
        string prefix = source[start..offset];
        var candidates = new HashSet<string>(Keywords, StringComparer.Ordinal);
        candidates.UnionWith(Builtins);
        try
        {
            foreach (var token in new Lexer(source, includeComments: true).Scan())
            {
                if (token.Kind == TokenKind.Label) { candidates.Add(token.Text); candidates.Add("§" + token.Text); }
                if (token.Kind == TokenKind.Name && !Keywords.Contains(token.Text)) candidates.Add(token.Text);
                if (token.Kind == TokenKind.Name && (token.Text == "niveaugourou" || token.Text is "entier" or "chaine" or "chances" or "pingouin" or "bush" or "caractere"))
                {
                    int next = token.Start + token.Length;
                    while (next < source.Length && char.IsWhiteSpace(source[next])) next++;
                    int end = next;
                    while (end < source.Length && (char.IsLetterOrDigit(source[end]) || source[end] == '_')) end++;
                    if (end > next) candidates.Add(source[next..end]);
                }
            }
        }
        catch { /* Incomplete source is normal while the user is typing. */ }
        return candidates.Where(value => prefix.Length == 0 || value.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            .OrderBy(value => value, StringComparer.OrdinalIgnoreCase)
            .Select(value => new GotoCompletion(value, Keywords.Contains(value) ? "mot-clef" : Builtins.Contains(value, StringComparer.Ordinal) ? "fonction native" : "symbole"))
            .ToArray();
    }

    public static string RenderHtml(string source)
    {
        ArgumentNullException.ThrowIfNull(source);
        IReadOnlyList<Token> tokens;
        try { tokens = new Lexer(source, includeComments: true).Scan(); }
        catch { return WebUtility.HtmlEncode(source); }
        var html = new StringBuilder(source.Length + tokens.Count * 32);
        int cursor = 0;
        foreach (var token in tokens)
        {
            if (token.Kind is TokenKind.NewLine or TokenKind.End || token.Length <= 0) continue;
            if (token.Start > cursor) html.Append(WebUtility.HtmlEncode(source[cursor..token.Start]));
            var raw = source.Substring(token.Start, token.Length);
            string category = Classify(token);
            html.Append("<span class=\"gpp-token gpp-").Append(category).Append("\">")
                .Append(WebUtility.HtmlEncode(raw)).Append("</span>");
            cursor = token.Start + token.Length;
        }
        if (cursor < source.Length) html.Append(WebUtility.HtmlEncode(source[cursor..]));
        return html.ToString();
    }

    private static string Classify(Token token) => token.Kind switch
    {
        TokenKind.Comment => "comment",
        TokenKind.String => "string",
        TokenKind.Character => "character",
        TokenKind.Integer or TokenKind.Decimal or TokenKind.GuruLevel or TokenKind.Probability => "number",
        TokenKind.Regex => "regex",
        TokenKind.Label => "label",
        TokenKind.CaseMarker => "case",
        TokenKind.Name when Keywords.Contains(token.Text) => "keyword",
        TokenKind.Name when Builtins.Contains(token.Text, StringComparer.Ordinal) => "builtin",
        TokenKind.Operator => "operator",
        _ => "identifier"
    };

    private static GotoDiagnostic ToDiagnostic(string source, string message)
    {
        int line = 1;
        var match = Regex.Match(message, @"line (\d+):");
        if (match.Success && int.TryParse(match.Groups[1].Value, out int parsed)) line = Math.Max(1, parsed - 1);
        int lineStart = 0;
        for (int current = 1; current < line && lineStart < source.Length; current++)
        {
            int newline = source.IndexOf('\n', lineStart);
            if (newline < 0) { lineStart = source.Length; break; }
            lineStart = newline + 1;
        }
        int lineEnd = source.IndexOf('\n', lineStart);
        if (lineEnd < 0) lineEnd = source.Length;
        string detail = Regex.Replace(message, @"^line \d+:\s*", "");
        return new(line, lineStart, Math.Max(0, lineEnd - lineStart), detail);
    }
}

public sealed record GotoEditorToken(string Kind, string Text, int Line, int Start, int Length);
public sealed record GotoDiagnostic(int Line, int Start, int Length, string Message);
public sealed record GotoCompletion(string Label, string Detail);
public sealed record GotoLanguageAnalysis(IReadOnlyList<GotoEditorToken> Tokens, IReadOnlyList<GotoDiagnostic> Diagnostics);
