using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using GotoPP;

var root = FindRepositoryRoot(AppContext.BaseDirectory);
var docsRoot = Path.Combine(root, "doc", "markdown");
var manifestPath = Path.Combine(root, "tests", "docs", "manifest.json");
var entries = JsonSerializer.Deserialize<ManifestEntry[]>(File.ReadAllText(manifestPath), new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? [];
var entryMap = entries.ToDictionary(entry => (entry.File, entry.Sha256));
var foundEntries = new HashSet<(string File, string Sha256)>();
var fence = new Regex("(?ms)^```gotopp\\s*\\r?\\n(.*?)^```\\s*$", RegexOptions.CultureInvariant);
int checkedCount = 0, skippedCount = 0, failures = 0;
var perFile = new Dictionary<string, (int Passed, int Skipped)>(StringComparer.Ordinal);

foreach (string path in Directory.EnumerateFiles(docsRoot, "*.md", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
{
    string relativePath = Path.GetRelativePath(root, path).Replace('\\', '/');
    string document = File.ReadAllText(path);
    int blockNumber = 0;
    foreach (Match example in fence.Matches(document))
    {
        blockNumber++;
        checkedCount++;
        string source = example.Groups[1].Value;
        string hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(source))).ToLowerInvariant();
        var key = (relativePath, hash);
        entryMap.TryGetValue(key, out ManifestEntry? entry);
        string fullSource = "niveaugourou 0\n" + (entry?.Initialization is { Length: > 0 } initialization ? initialization + "\n" : "") + source;
        try
        {
            Compiler.Compile(fullSource, new GotoModuleRegistry());
            if (entry?.Reason is not null)
            {
                Console.Error.WriteLine($"STALE SKIP {relativePath} block {blockNumber} ({hash}): documentation example now compiles; remove its exemption.");
                failures++;
            }
            else
            {
                if (entry is not null) foundEntries.Add(key);
                var counts=perFile.GetValueOrDefault(relativePath);
                perFile[relativePath]=(counts.Passed+1,counts.Skipped);
            }
        }
        catch (Exception error)
        {
            if (entry?.Reason is not null)
            {
                foundEntries.Add(key);
                Console.WriteLine($"EXEMPT {relativePath} block {blockNumber}: {error.Message} (manifest: {entry.Reason})");
                skippedCount++;
                perFile[relativePath] = perFile.GetValueOrDefault(relativePath) with { Skipped = perFile.GetValueOrDefault(relativePath).Skipped + 1 };
            }
            else
            {
                Console.Error.WriteLine($"FAIL {relativePath} block {blockNumber}: {error.Message}");
                failures++;
            }
        }
    }
}

foreach (var entry in entries)
    if (!foundEntries.Contains((entry.File, entry.Sha256)))
    {
        Console.Error.WriteLine($"STALE SKIP {entry.File} ({entry.Sha256}): example was removed or its contents changed; review the exemption.");
        failures++;
    }

foreach (var entry in perFile.OrderBy(entry => entry.Key, StringComparer.Ordinal))
    Console.WriteLine($"{entry.Key}: {entry.Value.Passed} compiled, {entry.Value.Skipped} exempted");
Console.WriteLine($"Documentation examples: {checkedCount - skippedCount} compiled, {skippedCount} explicitly exempted, {failures} failures.");
return failures == 0 ? 0 : 1;

static string FindRepositoryRoot(string start)
{
    for (DirectoryInfo? directory = new(start); directory is not null; directory = directory.Parent)
        if (File.Exists(Path.Combine(directory.FullName, "GotoSharp", "GotoSharp.csproj"))) return directory.FullName;
    throw new DirectoryNotFoundException("Could not find repository root containing GotoSharp/GotoSharp.csproj.");
}

sealed record ManifestEntry(string File, string Sha256, string? Reason, string? Initialization);
