const { spawn } = require('node:child_process');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const server = path.join(root, 'GotoSharp.LanguageServer', 'bin', 'Debug', 'net10.0', 'GotoSharp.LanguageServer.dll');
const serverProcess = spawn('dotnet', [server], { stdio: ['pipe', 'pipe', 'inherit'] });
let buffer = Buffer.alloc(0);
const messages = [];

serverProcess.stdout.on('data', chunk => {
    buffer = Buffer.concat([buffer, chunk]);
    while (true) {
        const headerEnd = buffer.indexOf('\r\n\r\n');
        if (headerEnd < 0) break;
        const header = buffer.subarray(0, headerEnd).toString('ascii');
        const length = Number(header.match(/Content-Length:\s*(\d+)/i)?.[1]);
        if (!Number.isFinite(length) || buffer.length < headerEnd + 4 + length) break;
        const body = buffer.subarray(headerEnd + 4, headerEnd + 4 + length);
        buffer = buffer.subarray(headerEnd + 4 + length);
        messages.push(JSON.parse(body.toString('utf8')));
    }
});

function send(message) {
    const body = Buffer.from(JSON.stringify(message));
    serverProcess.stdin.write(`Content-Length: ${body.length}\r\n\r\n`);
    serverProcess.stdin.write(body);
}

async function waitFor(predicate) {
    const deadline = Date.now() + 8000;
    while (Date.now() < deadline) {
        const found = messages.find(predicate);
        if (found) return found;
        await new Promise(resolve => setTimeout(resolve, 20));
    }
    throw new Error('Timed out waiting for language server response');
}

async function main() {
    send({ jsonrpc: '2.0', id: 1, method: 'initialize', params: { initializationOptions: { guruLevel: 0 }, capabilities: {} } });
    await waitFor(message => message.id === 1 && message.result?.capabilities?.completionProvider);
    send({ jsonrpc: '2.0', method: 'initialized', params: {} });
    const uri = 'file:///smoke.gpp';
    const source = 'GOTOPRINTDUTEXTE(«Salut» )';
    send({ jsonrpc: '2.0', method: 'textDocument/didOpen', params: { textDocument: { uri, languageId: 'gotopp', version: 1, text: source } } });
    const diagnostics = await waitFor(message => message.method === 'textDocument/publishDiagnostics' && message.params?.uri === uri);
    if (diagnostics.params.diagnostics.length !== 0) throw new Error(`Unexpected valid-source diagnostic: ${JSON.stringify(diagnostics.params.diagnostics)}`);
    send({ jsonrpc: '2.0', id: 2, method: 'textDocument/completion', params: { textDocument: { uri }, position: { line: 0, character: 9 } } });
    const completion = await waitFor(message => message.id === 2);
    if (!completion.result.some(item => item.label === 'GOTOPRINTDUTEXTE')) throw new Error('Native function completion is missing');
    send({ jsonrpc: '2.0', id: 3, method: 'textDocument/semanticTokens/full', params: { textDocument: { uri } } });
    const tokens = await waitFor(message => message.id === 3);
    if (!tokens.result.data.length) throw new Error('Semantic token response is empty');
    send({ jsonrpc: '2.0', method: 'textDocument/didChange', params: { textDocument: { uri, version: 2 }, contentChanges: [{ text: 'GOTOPRINTDUTEXTE(«inachevé' }] } });
    const broken = await waitFor(message => message.method === 'textDocument/publishDiagnostics' && message.params?.diagnostics?.length > 0);
    if (!broken.params.diagnostics[0].message.includes('unterminated string')) throw new Error('Invalid-source diagnostic has the wrong message');
    send({ jsonrpc: '2.0', id: 4, method: 'shutdown', params: null });
    await waitFor(message => message.id === 4);
    send({ jsonrpc: '2.0', method: 'exit', params: null });
    console.log('Language server protocol smoke checks passed.');
}

main().catch(error => { console.error(error); serverProcess.kill(); process.exitCode = 1; });
process.on('exit', () => { if (!serverProcess.killed) serverProcess.kill(); });
