using GotoPP;

static void Require(bool value, string message)
{
    if (!value) throw new InvalidOperationException(message);
}

const string valid = "GOTO commentaire\n#! commentaire bloc !#\n§debut\nGOTOPRINTDUTEXTE(«Salut» )";
var analysis = GotoLanguageService.Analyze(valid);
Require(analysis.Diagnostics.Count == 0, "valid source must have no diagnostics");
var bebeKeyword=GotoLanguageService.Analyze("BEBE AutreType");
Require(bebeKeyword.Tokens.First(token=>token.Text=="BEBE").Kind=="keyword", "BEBE must be highlighted as a language keyword");
var label = analysis.Tokens.Single(token => token.Kind == "label");
Require(valid.Substring(label.Start, label.Length) == "§debut", "label token offsets must include its sigil");
var text = analysis.Tokens.Single(token => token.Kind == "string");
Require(valid.Substring(text.Start, text.Length) == "«Salut»", "string token offsets must include delimiters");

var broken = GotoLanguageService.Analyze("GOTOPRINTDUTEXTE(«inachevé");
Require(broken.Diagnostics.Count == 1, "invalid source must return a diagnostic");
Require(broken.Diagnostics[0].Message.Contains("unterminated string", StringComparison.Ordinal), "diagnostic must explain the lexical error");

const string lineSixError = "GOTOPRINTDUTEXTE(«ok» )\nAC\nAC\nAC\nAC\nPingouin! p";
var lineSixAnalysis = GotoLanguageService.Analyze(lineSixError, 2);
Require(lineSixAnalysis.Diagnostics.Count == 1, "unknown source type must produce a diagnostic");
Require(lineSixAnalysis.Diagnostics[0].Line == 6, "diagnostic must point at the actual source line without a synthetic guru directive");
Require(lineSixAnalysis.Diagnostics[0].Start == lineSixError.LastIndexOf("Pingouin", StringComparison.Ordinal), "diagnostic source offset must match the failing line");

const string unknownMember = "niveaugourou 2\ntroupeau Pingouin\npingouin nom\nfintroupeau\nPingouin! p\np@nm=«x»";
var memberAnalysis = GotoLanguageService.Analyze(unknownMember, 2);
int memberStart = unknownMember.LastIndexOf("nm", StringComparison.Ordinal);
Require(memberAnalysis.Diagnostics.Single().Start == memberStart && memberAnalysis.Diagnostics.Single().Length == 2, "unknown member diagnostic must identify only the misspelled symbol");
Require(GotoLanguageService.RenderHtml(unknownMember,memberStart,2).Contains("class=\"gpp-error-token\">nm</span>",StringComparison.Ordinal), "the highlighted editor markup must underline only the erroneous token");

const string symbols = "entier score=*(1)\nsc";
Require(GotoLanguageService.Complete(symbols, symbols.Length).Any(item => item.Label == "score"), "completion must include declared variables");
Require(GotoLanguageService.Complete("GOTOPRINT", 9).Any(item => item.Label == "GOTOPRINTDUTEXTE"), "completion must include registered native functions");
Require(GotoLanguageService.RenderHtml("GOTOPRINTDUTEXTE(«a&b») ").Contains("&amp;", StringComparison.Ordinal), "highlighted markup must HTML-encode source text");

Console.WriteLine("Language service smoke checks passed.");
