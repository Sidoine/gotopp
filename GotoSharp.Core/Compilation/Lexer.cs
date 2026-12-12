using System.Text;

namespace GotoPP;

internal enum TokenKind { Name, Integer, Decimal, Character, String, Regex, Operator, Label, CaseMarker, GuruLevel, Probability, Comment, NewLine, End }
internal sealed record Token(TokenKind Kind, string Text, int Line, int Start, int Length);

internal sealed class Lexer(string source, bool includeComments = false)
{
    private readonly List<Token> tokens = [];
    private int pos, line = 1;

    private void Add(TokenKind kind, string text, int start, int end, int tokenLine) => tokens.Add(new(kind, text, tokenLine, start, end - start));

    public IReadOnlyList<Token> Scan()
    {
        while (pos < source.Length)
        {
            char c = source[pos];
            if(c=='^'&&IsLineBreak(pos+1)){pos++;while(Peek(0) is ' ' or '\t')pos++;if(source[pos]=='\r'&&Peek(1)=='\n')pos++;pos++;line++;continue;}
            if(c=='^'&&Peek(1)=='^'){Operator();continue;}
            if(c=='^'){RegularExpression();continue;}
            if (c is '\r' or '\n') { Newline(); continue; }
            if (char.IsWhiteSpace(c)) { pos++; continue; }
            if (c=='?' && StartsCaseMarker()) { CaseMarker(); continue; }
            if (Starts("#!")) { BlockComment(); continue; }
            if (Starts("GOTO") && (pos + 4 == source.Length || !char.IsLetter(source[pos + 4]))) { int start=pos,tokenLine=line;while (pos < source.Length && source[pos] is not '\r' and not '\n') pos++;if(includeComments)Add(TokenKind.Comment,source[start..pos],start,pos,tokenLine);continue; }
            if (c is '¤' or '§') { Label(); continue; }
            if(c=='!'){if(char.IsDigit(Peek(1)))Probability();else Operator();continue;}
            if (c == '«') { String(); continue; }
            if (c == ';') { ControlCharacter(); continue; }
            if (c == '*' && Peek(1) == '(') { Integer(); continue; }
            if (c == '?' || (c == '*' && Peek(1) == '`')) { if (c == '?') Decimal(); else Character(); continue; }
            if (Starts("MULTIPLICATION") || Starts("RESTEDELADIVISIONPAR")) { int start=pos; var op=Starts("MULTIPLICATION")?"MULTIPLICATION":"RESTEDELADIVISIONPAR"; pos += op.Length; Add(TokenKind.Operator,op,start,pos,line); continue; }
            if (char.IsLetter(c)) { Name(tokens.Count>0&&tokens[^1] is {Kind:TokenKind.Operator,Text:"%"}); continue; }
            if(char.IsDigit(c)&&tokens.Count>0&&tokens[^1] is {Kind:TokenKind.Operator,Text:"%"}){int start=pos++;while(char.IsLetterOrDigit(Peek(0)))pos++;Add(TokenKind.Name,source[start..pos],start,pos,line);continue;}
            if (char.IsDigit(c) && tokens.Count>0 && tokens[^1] is {Kind:TokenKind.Name,Text:"niveaugourou"}) { var start=pos++;while(char.IsDigit(Peek(0)))pos++;Add(TokenKind.GuruLevel,source[start..pos],start,pos,line);continue; }
            if (c is '}' or '{' or '(' or ')' or '<' or '>' or '[' or ']' or '+' or '-' or '~' or ':' or '=' or '*' or '&' or '%' or '|' or '_' or '/' or '@' or '#' or '^' or '"' or '`' or ',' or '$' or '.') { Operator(); continue; }
            throw Error($"unexpected character '{c}'");
        }
        Add(TokenKind.End, "", pos, pos, line);
        return tokens;
    }
    private char Peek(int n) => pos + n < source.Length ? source[pos + n] : '\0';
    private bool IsLineBreak(int at)=>at<source.Length&&source[at] is '\r' or '\n';
    private bool Starts(string s) => source.AsSpan(pos).StartsWith(s, StringComparison.Ordinal);
    private void Newline() { int start=pos,tokenLine=line;if (source[pos] == '\r' && Peek(1) == '\n') pos++; pos++; Add(TokenKind.NewLine, "\n", start,pos,line++); }
    private void BlockComment() { int start=pos,tokenLine=line;pos += 2; while (pos < source.Length && !Starts("!#")) { if (source[pos] == '\n') line++; pos++; } if (pos == source.Length) throw Error("unterminated block comment"); pos += 2;if(includeComments)Add(TokenKind.Comment,source[start..pos],start,pos,tokenLine); }
    private void Name(bool allowDigits=false) { bool qualifiedSegment=tokens.Count>0&&tokens[^1] is {Kind:TokenKind.Operator,Text:"."};int start = pos++,tokenLine=line; while (char.IsLetter(Peek(0))||((allowDigits||qualifiedSegment)&&char.IsDigit(Peek(0)))) pos++; Add(TokenKind.Name, source[start..pos],start,pos,tokenLine); }
    private void Label() { int tokenStart=pos++; int start = pos,tokenLine=line; while (char.IsLetterOrDigit(Peek(0))) pos++; if (start == pos) throw Error("label requires a name"); Add(TokenKind.Label, source[start..pos],tokenStart,pos,tokenLine); }
    private void Integer() { int start = pos,tokenLine=line; pos += 2; if (Peek(0) == '-') pos++; while (char.IsDigit(Peek(0))) pos++; if (Peek(0) != ')') throw Error("integer constant must end with )"); pos++; Add(TokenKind.Integer, source[start..pos],start,pos,tokenLine); }
    private void Decimal()
    {
        int start=pos++,tokenLine=line;if(Peek(0)=='-')pos++;
        while(char.IsDigit(Peek(0)))pos++;
        if(Peek(0)==','){pos++;while(char.IsDigit(Peek(0)))pos++;}
        if(Peek(0) is 'ê' or 'Ê')
        {
            pos++;if(Peek(0) is '+' or '-')pos++;int exponentStart=pos;
            while(char.IsDigit(Peek(0)))pos++;
            if(exponentStart==pos)throw Error("decimal exponent requires digits");
        }
        Add(TokenKind.Decimal,source[start..pos],start,pos,tokenLine);
    }
    private bool StartsCaseMarker(){int end=source.IndexOf('?',pos+1);if(end<0||source.AsSpan(pos,end-pos).Contains('\n')||char.IsLetterOrDigit(Peek(end-pos+1)))return false;string candidate=source[(pos+1)..end].Trim();static bool SignedDigits(string value)=>value.Length>0&&(value[0]=='-'?value.Length>1&&value[1..].All(char.IsDigit):value.All(char.IsDigit));bool integer=SignedDigits(candidate)||candidate.StartsWith("*(",StringComparison.Ordinal)&&candidate.EndsWith(')')&&SignedDigits(candidate[2..^1]);bool character=candidate.Length>=4&&candidate.StartsWith("*`",StringComparison.Ordinal)&&candidate[3]=='\''&&(candidate.Length==4||candidate[4..].Trim()=="enentier");bool control=candidate is ";n" or ";r" or ";t" or ";0" or ";n enentier" or ";r enentier" or ";t enentier" or ";0 enentier";bool namedConstant=candidate.StartsWith('&')&&candidate.Length>1&&candidate[1..].All(char.IsLetter);bool typeName=candidate.Length>0&&char.IsLetter(candidate[0])&&candidate.All(ch=>char.IsLetterOrDigit(ch)||ch is '.' or '!');return integer||character||control||namedConstant||typeName||candidate.Equals("default",StringComparison.OrdinalIgnoreCase)||candidate.Equals("défaut",StringComparison.OrdinalIgnoreCase);}
    private void CaseMarker(){int tokenStart=pos++,start=pos,tokenLine=line;while(Peek(0)!='?')pos++;string value=source[start..pos];pos++;Add(TokenKind.CaseMarker,value,tokenStart,pos,tokenLine);}
    private void Probability(){int tokenStart=pos++,start=pos,tokenLine=line;while(char.IsDigit(Peek(0)))pos++;if(start==pos)throw Error("expected a skip percentage after !");Add(TokenKind.Probability,source[start..pos],tokenStart,pos,tokenLine);}
    private void Character() { int start=pos,tokenLine=line;pos += 2; if (Peek(0) == '\0' || Peek(1) != '\'') throw Error("character constant must be written *`x'"); string value=source[pos..(pos + 1)];pos += 2;Add(TokenKind.Character,value,start,pos,tokenLine); }
    private void ControlCharacter(){int start=pos++,tokenLine=line;char value='\n';if(Peek(0) is 'n' or 'r' or 't' or '0'){value=Peek(0) switch{'n'=>'\n','r'=>'\r','t'=>'\t','0'=>'\0',_=>'\n'};pos++;}Add(TokenKind.Character,value.ToString(),start,pos,tokenLine);}
    private void String() { int start=pos++,tokenLine=line; var b = new StringBuilder(); while (pos < source.Length && Peek(0) != '»') { if (Peek(0) == ';' && Peek(1) == ';') { b.Append(';'); pos += 2; } else if (Peek(0) == ';') { pos++; char e=Peek(0); b.Append(e switch { 'n'=>'\n','r'=>'\r','t'=>'\t','0'=>'\0','«'=>'«', _=>e }); pos++; } else { if (Peek(0)=='\n') line++; b.Append(Peek(0)); pos++; } } if (pos == source.Length) throw Error("unterminated string"); pos++;Add(TokenKind.String,b.ToString(),start,pos,tokenLine); }
    private void RegularExpression()
    {
        int tokenStart=pos++,tokenLine=line;char delimiter=Peek(0);if(delimiter is '\0' or '\r' or '\n' or ' ' or '\t')throw Error("regular expression requires a delimiter");pos++;
        var pattern=new StringBuilder();bool closed=false;
        while(pos<source.Length)
        {
            char current=Peek(0);
            if(current==delimiter){pos++;closed=true;break;}
            if(current=='\\'&&Peek(1)==delimiter){pattern.Append(delimiter);pos+=2;continue;}
            if(current=='\\'&&Peek(1)!='\0'){pattern.Append(current).Append(Peek(1));pos+=2;continue;}
            pattern.Append(current);pos++;
        }
        if(!closed)throw Error("unterminated regular expression");int flagsStart=pos;while(char.IsLetter(Peek(0)))pos++;Add(TokenKind.Regex,pattern+"\0"+source[flagsStart..pos],tokenStart,pos,tokenLine);
    }
    private void Operator() { int start=pos,tokenLine=line;string op = ""; foreach (var candidate in new[] { "|*", "|+", "|<", "|>", "^^", "==", "=+", "=-", "*=", ":=", "++", "+", "-", "~", ":", "*", "=", "&", "%", "$", "_", "/", "@", "#", "|", "{", "}", "(", ")", "<", ">", "[", "]", "^", "\"", "`", ",", "!", "." }) if (Starts(candidate)) { op=candidate; break; } if (op.Length == 0) throw Error("unknown operator"); pos += op.Length; Add(TokenKind.Operator,op,start,pos,tokenLine); }
    private Exception Error(string message) => new($"line {line}: {message}");
}
