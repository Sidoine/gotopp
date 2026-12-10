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
        return LoadWithNamespaces(entryPath,initialGuruLevel).Text;
    }

    public static LoadedGotoSource LoadWithNamespaces(string entryPath,int initialGuruLevel=1,string? projectPath=null)
    {
        var loaded=new HashSet<string>(OperatingSystem.IsWindows()?StringComparer.OrdinalIgnoreCase:StringComparer.Ordinal);
        var output=new StringBuilder();var namespaces=new List<string>();int guruLevel=initialGuruLevel;
        Expand(Path.GetFullPath(entryPath),loaded,ref guruLevel,projectPath,output,namespaces);
        return new LoadedGotoSource(output.ToString(),namespaces);
    }

    private static void Expand(string path,HashSet<string> loaded,ref int guruLevel,string? projectPath,StringBuilder output,List<string> namespaces)
    {
        path=Path.GetFullPath(path);
        if(!loaded.Add(path))return;
        string sourceNamespace=NamespaceForFile(path,projectPath);
        foreach(var line in File.ReadLines(path))
        {
            var guru=GuruDirective().Match(line);if(guru.Success)guruLevel=int.Parse(guru.Groups[1].Value,System.Globalization.CultureInfo.InvariantCulture);
            var match=IncludeLine().Match(line);
            if(!match.Success){output.AppendLine(line);namespaces.Add(sourceNamespace);continue;}
            if(guruLevel>2)throw new Exception($"GOTOBIBLIOTHEQUE is unavailable at guru level {guruLevel}; maximum is 2");
            var includePath=Resolve(match.Groups[1].Value,Path.GetDirectoryName(path)!);
            Expand(includePath,loaded,ref guruLevel,projectPath,output,namespaces);
        }
    }

    internal static string NamespaceForFile(string sourcePath,string? projectPath=null)
    {
        string fullSource=Path.GetFullPath(sourcePath);string namespacePath;
        if(projectPath is null)namespacePath=Path.GetFileNameWithoutExtension(fullSource);
        else
        {
            string projectParent=Path.GetDirectoryName(Path.GetFullPath(projectPath))!;
            string relative=Path.GetRelativePath(projectParent,Path.ChangeExtension(fullSource,null));
            namespacePath=relative.StartsWith(".."+Path.DirectorySeparatorChar,StringComparison.Ordinal)||relative==".."
                ?Path.GetFileNameWithoutExtension(fullSource):Path.Combine(Path.GetFileName(projectParent),relative);
        }
        return string.Join('.',namespacePath.Split([Path.DirectorySeparatorChar,Path.AltDirectorySeparatorChar],StringSplitOptions.RemoveEmptyEntries).Select(SanitizeNamespaceSegment));
    }

    private static string SanitizeNamespaceSegment(string segment)
    {
        var normalized=new string(segment.Select(character=>char.IsLetterOrDigit(character)||character=='_'?character:'_').ToArray());
        if(normalized.Length==0)normalized="_";
        if(!char.IsLetter(normalized[0])&&normalized[0]!='_')normalized="_"+normalized;
        return normalized;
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

internal sealed record LoadedGotoSource(string Text,IReadOnlyList<string> NamespacesByLine)
{
    public string NamespaceForLine(int line)=>line>0&&line<=NamespacesByLine.Count?NamespacesByLine[line-1]:"";
}
