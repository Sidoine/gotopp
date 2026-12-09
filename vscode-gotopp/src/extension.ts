import * as vscode from 'vscode';
import { LanguageClient, LanguageClientOptions, ServerOptions } from 'vscode-languageclient/node';
import * as path from 'path';

let client: LanguageClient | undefined;

export async function activate(context: vscode.ExtensionContext): Promise<void> {
    const config = vscode.workspace.getConfiguration('gotopp');
    const command = config.get<string>('languageServerPath', 'dotnet');
    const dll = config.get<string>('languageServerDll', '${extensionPath}/server/GotoSharp.LanguageServer.dll')
        .replace('${extensionPath}', context.extensionPath);
    const serverOptions: ServerOptions = {
        command,
        args: [dll],
        options: { cwd: path.dirname(dll) }
    };
    const clientOptions: LanguageClientOptions = {
        documentSelector: [{ scheme: 'file', language: 'gotopp' }],
        initializationOptions: { guruLevel: config.get<number>('guruLevel', 3) }
    };
    client = new LanguageClient('gotoppLanguageServer', 'GOTO++ Language Server', serverOptions, clientOptions);
    context.subscriptions.push(client);
    await client.start();
}

export async function deactivate(): Promise<void> {
    if (client) await client.stop();
}
