using GotoPP;

static void Require(bool value, string message)
{
    if (!value) throw new InvalidOperationException(message);
}

const string valid = "GOTO commentaire\n#! commentaire bloc !#\n§debut\nGOTOPRINTDUTEXTE(«Salut» )";
var analysis = GotoLanguageService.Analyze(valid);
Require(analysis.Diagnostics.Count == 0, "valid source must have no diagnostics");
var label = analysis.Tokens.Single(token => token.Kind == "label");
Require(valid.Substring(label.Start, label.Length) == "§debut", "label token offsets must include its sigil");
var text = analysis.Tokens.Single(token => token.Kind == "string");
Require(valid.Substring(text.Start, text.Length) == "«Salut»", "string token offsets must include delimiters");

var broken = GotoLanguageService.Analyze("GOTOPRINTDUTEXTE(«inachevé");
Require(broken.Diagnostics.Count == 1, "invalid source must return a diagnostic");
Require(broken.Diagnostics[0].Message.Contains("unterminated string", StringComparison.Ordinal), "diagnostic must explain the lexical error");

const string symbols = "entier score=*(1)\nsc";
Require(GotoLanguageService.Complete(symbols, symbols.Length).Any(item => item.Label == "score"), "completion must include declared variables");
Require(GotoLanguageService.Complete("GOTOPRINT", 9).Any(item => item.Label == "GOTOPRINTDUTEXTE"), "completion must include registered native functions");
Require(GotoLanguageService.RenderHtml("GOTOPRINTDUTEXTE(«a&b») ").Contains("&amp;", StringComparison.Ordinal), "highlighted markup must HTML-encode source text");

Console.WriteLine("Language service smoke checks passed.");
