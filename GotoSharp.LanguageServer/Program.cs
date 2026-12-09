using System.Text;
using System.Text.Json;
using GotoPP;

Console.InputEncoding = new UTF8Encoding(false);
Console.OutputEncoding = new UTF8Encoding(false);
await new LanguageServer().RunAsync();

sealed class LanguageServer
{
    private readonly Dictionary<string, string> documents = new(StringComparer.Ordinal);
    private int guruLevel = 3;
    private static readonly string[] TokenTypes = ["keyword", "function", "variable", "number", "string", "comment", "operator", "label", "regexp", "character"];

    public async Task RunAsync()
    {
        while (await ReadMessageAsync() is { } message)
        {
            try { await DispatchAsync(message); }
            catch (Exception exception)
            {
                if (message.TryGetProperty("id", out var id)) await SendAsync(new { jsonrpc = "2.0", id, error = new { code = -32603, message = exception.Message } });
            }
        }
    }

    private async Task DispatchAsync(JsonElement message)
    {
        string method = message.GetProperty("method").GetString() ?? "";
        bool hasId = message.TryGetProperty("id", out JsonElement id);
        JsonElement parameters = message.TryGetProperty("params", out var p) ? p : default;
        switch (method)
        {
            case "initialize":
                if (parameters.TryGetProperty("initializationOptions", out var options) && options.TryGetProperty("guruLevel", out var configuredLevel) && configuredLevel.TryGetInt32(out int parsedLevel)) guruLevel = Math.Clamp(parsedLevel, 0, 3);
                await RespondAsync(id, new
                {
                    capabilities = new
                    {
                        textDocumentSync = 1,
                        completionProvider = new { resolveProvider = false, triggerCharacters = new[] { "%", "§", "¤" } },
                        hoverProvider = true,
                        semanticTokensProvider = new { legend = new { tokenTypes = TokenTypes, tokenModifiers = Array.Empty<string>() }, full = true }
                    },
                    serverInfo = new { name = "GOTO++ language service", version = "1.0" }
                });
                break;
            case "textDocument/didOpen":
                var opened = parameters.GetProperty("textDocument");
                documents[opened.GetProperty("uri").GetString()!] = opened.GetProperty("text").GetString() ?? "";
                await PublishDiagnosticsAsync(opened.GetProperty("uri").GetString()!);
                break;
            case "textDocument/didChange":
                string changedUri = parameters.GetProperty("textDocument").GetProperty("uri").GetString()!;
                var changes = parameters.GetProperty("contentChanges");
                if (changes.GetArrayLength() > 0) documents[changedUri] = changes[0].GetProperty("text").GetString() ?? "";
                await PublishDiagnosticsAsync(changedUri);
                break;
            case "textDocument/didClose":
                string closedUri = parameters.GetProperty("textDocument").GetProperty("uri").GetString()!;
                documents.Remove(closedUri);
                await SendAsync(new { jsonrpc = "2.0", method = "textDocument/publishDiagnostics", @params = new { uri = closedUri, diagnostics = Array.Empty<object>() } });
                break;
            case "textDocument/completion":
                string completionUri = parameters.GetProperty("textDocument").GetProperty("uri").GetString()!;
                string completionSource = documents.GetValueOrDefault(completionUri, "");
                int completionOffset = OffsetAt(completionSource, parameters.GetProperty("position"));
                var items = GotoLanguageService.Complete(completionSource, completionOffset).Select(item => new { label = item.Label, detail = item.Detail, kind = item.Detail == "mot-clef" ? 14 : item.Detail == "fonction native" ? 3 : 6, insertText = item.Label });
                await RespondAsync(id, items);
                break;
            case "textDocument/hover":
                string hoverUri = parameters.GetProperty("textDocument").GetProperty("uri").GetString()!;
                string hoverSource = documents.GetValueOrDefault(hoverUri, "");
                int hoverOffset = OffsetAt(hoverSource, parameters.GetProperty("position"));
                GotoEditorToken? hovered = null;
                try { hovered = GotoLanguageService.Tokenize(hoverSource).FirstOrDefault(token => hoverOffset >= token.Start && hoverOffset <= token.Start + token.Length); }
                catch { }
                string? hoverKind = hovered?.Kind switch { "builtin" => "fonction native", "keyword" => "mot-clef", "label" => "étiquette", "number" => "constante numérique", "string" => "chaîne", "identifier" => "identifiant", _ => null };
                await RespondAsync(id, hovered is null ? null : new { contents = new { kind = "markdown", value = $"**{hoverKind ?? "Token GOTO++"}**\n\n`{hovered.Text.Replace("`", "\\`")}`" } });
                break;
            case "textDocument/semanticTokens/full":
                string semanticUri = parameters.GetProperty("textDocument").GetProperty("uri").GetString()!;
                await RespondAsync(id, new { data = SemanticData(documents.GetValueOrDefault(semanticUri, "")) });
                break;
            case "shutdown":
                await RespondAsync(id, (object?)null);
                break;
            case "exit":
                Environment.Exit(0);
                break;
            default:
                if (hasId) await SendAsync(new { jsonrpc = "2.0", id, error = new { code = -32601, message = "Method not found" } });
                break;
        }
    }

    private async Task PublishDiagnosticsAsync(string uri)
    {
        string source = documents.GetValueOrDefault(uri, "");
        var diagnostics = GotoLanguageService.Analyze(source, guruLevel).Diagnostics.Select(diagnostic =>
        {
            var (line, character) = PositionAt(source, diagnostic.Start);
            var (endLine, endCharacter) = PositionAt(source, diagnostic.Start + diagnostic.Length);
            return new { range = new { start = new { line, character }, end = new { line = endLine, character = endCharacter } }, severity = 1, source = "GOTO++", message = diagnostic.Message };
        });
        await SendAsync(new { jsonrpc = "2.0", method = "textDocument/publishDiagnostics", @params = new { uri, diagnostics } });
    }

    private static int[] SemanticData(string source)
    {
        var data = new List<int>();
        int previousLine = 0, previousCharacter = 0;
        IReadOnlyList<GotoEditorToken> tokens;
        try { tokens = GotoLanguageService.Tokenize(source); }
        catch { return []; }
        foreach (var token in tokens)
        {
            int type = token.Kind switch { "keyword" => 0, "builtin" => 1, "identifier" => 2, "number" => 3, "string" => 4, "comment" => 5, "operator" => 6, "label" => 7, "regex" => 8, "character" => 9, _ => -1 };
            if (type < 0 || token.Length == 0) continue;
            int segmentStart = token.Start, tokenEnd = token.Start + token.Length;
            while (segmentStart < tokenEnd)
            {
                int segmentEnd = source.IndexOf('\n', segmentStart, tokenEnd - segmentStart);
                if (segmentEnd < 0) segmentEnd = tokenEnd;
                if (segmentEnd > segmentStart && source[segmentEnd - 1] == '\r') segmentEnd--;
                if (segmentEnd > segmentStart)
                {
                    var (line, character) = PositionAt(source, segmentStart);
                    int deltaLine = line - previousLine;
                    data.Add(deltaLine);
                    data.Add(deltaLine == 0 ? character - previousCharacter : character);
                    data.Add(segmentEnd - segmentStart);
                    data.Add(type);
                    data.Add(0);
                    previousLine = line;
                    previousCharacter = character;
                }
                int nextLine = source.IndexOf('\n', segmentEnd, tokenEnd - segmentEnd);
                segmentStart = nextLine < 0 ? tokenEnd : nextLine + 1;
            }
        }
        return data.ToArray();
    }

    private static int OffsetAt(string text, JsonElement position)
    {
        int wantedLine = position.GetProperty("line").GetInt32(), character = position.GetProperty("character").GetInt32();
        int offset = 0;
        while (wantedLine-- > 0 && offset < text.Length) { int newline = text.IndexOf('\n', offset); offset = newline < 0 ? text.Length : newline + 1; }
        return Math.Min(text.Length, offset + character);
    }

    private static (int line, int character) PositionAt(string text, int offset)
    {
        offset = Math.Clamp(offset, 0, text.Length);
        int line = 0, lineStart = 0;
        for (int i = 0; i < offset; i++) if (text[i] == '\n') { line++; lineStart = i + 1; }
        return (line, offset - lineStart);
    }

    private static async Task<JsonElement?> ReadMessageAsync()
    {
        var input = Console.OpenStandardInput();
        int contentLength = -1;
        while (true)
        {
            string? line = await ReadHeaderLineAsync(input);
            if (line is null) return null;
            if (line.Length == 0) break;
            if (line.StartsWith("Content-Length:", StringComparison.OrdinalIgnoreCase) && int.TryParse(line.AsSpan(15).Trim(), out int size)) contentLength = size;
        }
        if (contentLength < 0) return null;
        byte[] body = new byte[contentLength];
        int read = 0;
        while (read < body.Length) { int count = await input.ReadAsync(body.AsMemory(read)); if (count == 0) return null; read += count; }
        using var document = JsonDocument.Parse(body);
        return document.RootElement.Clone();
    }

    private static async Task<string?> ReadHeaderLineAsync(Stream stream)
    {
        var bytes = new List<byte>();
        while (true)
        {
            int value = await stream.ReadByteAsync();
            if (value < 0) return bytes.Count == 0 ? null : Encoding.ASCII.GetString(bytes.ToArray());
            if (value == '\n') { if (bytes.Count > 0 && bytes[^1] == '\r') bytes.RemoveAt(bytes.Count - 1); return Encoding.ASCII.GetString(bytes.ToArray()); }
            bytes.Add((byte)value);
        }
    }

    private static Task RespondAsync(JsonElement id, object? result) => SendAsync(new { jsonrpc = "2.0", id, result });

    private static async Task SendAsync(object message)
    {
        byte[] body = JsonSerializer.SerializeToUtf8Bytes(message);
        var output = Console.OpenStandardOutput();
        byte[] header = Encoding.ASCII.GetBytes($"Content-Length: {body.Length}\r\n\r\n");
        await output.WriteAsync(header);
        await output.WriteAsync(body);
        await output.FlushAsync();
    }
}

static class StreamExtensions
{
    public static async ValueTask<int> ReadByteAsync(this Stream stream)
    {
        byte[] buffer = new byte[1];
        int read = await stream.ReadAsync(buffer.AsMemory(0, 1));
        return read == 0 ? -1 : buffer[0];
    }
}
