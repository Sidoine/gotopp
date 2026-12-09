using System.Text;
using System.Text.RegularExpressions;

namespace GotoPP;

// Expands source libraries in place, matching GOTOBIBLIOTHEQUE's include-once behavior.
internal static partial class GotoSourceLoader
{
    [GeneratedRegex("^\\s*GOTOBIBLIOTHEQUE\\s+([^\\s]+)\\s*$",RegexOptions.CultureInvariant)]
    private static partial Regex IncludeLine();
    [GeneratedRegex("^\\s*niveaugourou\\s+([0-3])\\s*$",RegexOptions.CultureInvariant)]
    private static partial Regex GuruDirective();

    public static string Load(string entryPath,int initialGuruLevel=1)
    {
        var loaded=new HashSet<string>(OperatingSystem.IsWindows()?StringComparer.OrdinalIgnoreCase:StringComparer.Ordinal);
        int guruLevel=initialGuruLevel;return Expand(Path.GetFullPath(entryPath),loaded,ref guruLevel);
    }

    private static string Expand(string path,HashSet<string> loaded,ref int guruLevel)
    {
        path=Path.GetFullPath(path);
        if(!loaded.Add(path))return "";
        var output=new StringBuilder();
        foreach(var line in File.ReadLines(path))
        {
            var guru=GuruDirective().Match(line);if(guru.Success)guruLevel=int.Parse(guru.Groups[1].Value,System.Globalization.CultureInfo.InvariantCulture);
            var match=IncludeLine().Match(line);
            if(!match.Success){output.AppendLine(line);continue;}
            if(guruLevel>2)throw new Exception($"GOTOBIBLIOTHEQUE is unavailable at guru level {guruLevel}; maximum is 2");
            var includePath=Resolve(match.Groups[1].Value,Path.GetDirectoryName(path)!);
            output.Append(Expand(includePath,loaded,ref guruLevel));
            if(output.Length>0&&output[^1]!='\n')output.AppendLine();
        }
        return output.ToString();
    }

    private static string Resolve(string name,string sourceDirectory)
    {
        var bases=new[]{sourceDirectory,Environment.CurrentDirectory,Path.Combine(Environment.CurrentDirectory,"lib"),Path.Combine(AppContext.BaseDirectory,"lib")};
        var extensions=Path.HasExtension(name)?new[]{""}:new[]{".gpp",".gpt"};
        foreach(var basePath in bases)
            foreach(var extension in extensions)
            {
                var candidate=Path.IsPathRooted(name)?name+extension:Path.Combine(basePath,name+extension);
                if(File.Exists(candidate))return Path.GetFullPath(candidate);
            }
        throw new FileNotFoundException($"GOTOBIBLIOTHEQUE source '{name}' was not found",name);
    }
}
