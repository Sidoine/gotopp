using System.Globalization;
using System.Text.Json;

namespace GotoPP;

/// <summary>Configuration for a GOTO++ project described by a top-level YAML mapping.</summary>
public sealed record GotoProjectFile(string ProjectPath,string EntryPoint,int NiveauGourou,string Version)
{
    public const string DefaultFileName="majeur.yml";
    public const string CurrentLanguageVersion="pi";

    public static GotoProjectFile Load(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        string fullPath=Path.GetFullPath(path);
        var values=new Dictionary<string,(string Value,int Line)>(StringComparer.Ordinal);
        int lineNumber=0;
        foreach(string rawLine in File.ReadLines(fullPath))
        {
            lineNumber++;
            string line=rawLine.Trim();
            if(line.Length==0||line=="---"||line=="..."||line.StartsWith('#'))continue;
            int colon=line.IndexOf(':');
            if(colon<=0)throw new FormatException($"{fullPath}:{lineNumber}: expected a YAML key: value entry");
            string key=line[..colon].Trim();
            if(key.Length==0||key.Any(c=>!char.IsAsciiLetterOrDigit(c)&&c!='_'&&c!='-'))
                throw new FormatException($"{fullPath}:{lineNumber}: invalid project setting name '{key}'");
            string value=ParseScalar(StripComment(line[(colon+1)..]).Trim(),fullPath,lineNumber);
            key=key switch{"entrypoint" or "entry_point" or "point-entree"=>"point_entree",_=>key};
            if(key is not ("point_entree" or "niveaugourou" or "version"))
                throw new FormatException($"{fullPath}:{lineNumber}: unknown GOTO++ project setting '{key}'");
            if(!values.TryAdd(key,(value,lineNumber)))
                throw new FormatException($"{fullPath}:{lineNumber}: project setting '{key}' is declared more than once");
        }

        string entry=values.GetValueOrDefault("point_entree").Value;
        if(string.IsNullOrWhiteSpace(entry))entry="majeur.gpp";
        entry=Path.GetFullPath(entry,Path.GetDirectoryName(fullPath)!);
        int guru=3;
        if(values.TryGetValue("niveaugourou",out var guruValue)&&guruValue.Value.Length>0
            &&(!int.TryParse(guruValue.Value,NumberStyles.None,CultureInfo.InvariantCulture,out guru)||guru is <0 or >3))
            throw new FormatException($"{fullPath}:{guruValue.Line}: niveaugourou must be an integer from 0 to 3");
        string version=values.TryGetValue("version",out var versionValue)&&versionValue.Value.Length>0?versionValue.Value:CurrentLanguageVersion;
        if(version!=CurrentLanguageVersion)
            throw new FormatException($"{fullPath}: unsupported GOTO++ language version '{version}'; this compiler supports '{CurrentLanguageVersion}'");
        return new GotoProjectFile(fullPath,entry,guru,version);
    }

    private static string StripComment(string value)
    {
        char quote='\0';bool escaped=false;
        for(int i=0;i<value.Length;i++)
        {
            char current=value[i];
            if(quote=='"')
            {
                if(escaped){escaped=false;continue;}
                if(current=='\\'){escaped=true;continue;}
                if(current=='"')quote='\0';
            }
            else if(quote=='\'')
            {
                if(current=='\''&&i+1<value.Length&&value[i+1]=='\''){i++;continue;}
                if(current=='\'')quote='\0';
            }
            else if(current is '"' or '\'')quote=current;
            else if(current=='#'&&(i==0||char.IsWhiteSpace(value[i-1])))return value[..i];
        }
        return value;
    }

    private static string ParseScalar(string value,string path,int line)
    {
        if(value.Length==0||value is "null" or "Null" or "NULL" or "~")return "";
        if(value[0]=='\'')
        {
            if(value.Length<2||value[^1]!='\'')throw new FormatException($"{path}:{line}: unterminated single-quoted YAML value");
            return value[1..^1].Replace("''","'",StringComparison.Ordinal);
        }
        if(value[0]=='"')
        {
            try{return JsonSerializer.Deserialize<string>(value)??"";}
            catch(JsonException error){throw new FormatException($"{path}:{line}: invalid double-quoted YAML value",error);}
        }
        if(value.Any(char.IsWhiteSpace)&&value.Contains(':'))
            throw new FormatException($"{path}:{line}: quote project values containing a colon");
        return value;
    }
}
