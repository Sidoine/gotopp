# GOTO++ Language Support

Extension VS Code pour les fichiers `.gpp` et `.gpt`, et les blocs Markdown `gotopp`.

Elle partage l'analyseur C# de GotoSharp.Core avec le playground et le site : coloration syntaxique, diagnostic de compilation, complétion des mots-clefs, fonctions natives, variables et étiquettes, ainsi qu'une info-bulle de type de token.

## Construire et installer

Prérequis : le SDK .NET 10, Node.js et npm.

Depuis ce dossier, exécuter :

```powershell
npm install
npm run compile
npm run package-server
npm run package
```

La commande produit un fichier `.vsix`, installable avec **Extensions: Install from VSIX...** dans VS Code. Le serveur est publié avec le VSIX et nécessite le runtime .NET 10 sur la machine. `gotopp.languageServerPath` permet de choisir une autre commande `dotnet` si nécessaire.

Dans les fichiers Markdown, utiliser une clôture comme suit :

````markdown
```gotopp
GOTOPRINTDUTEXTE(«Bonjour !»)
```
````

Le playground et les blocs Markdown du site utilisent le même service de langage C# compilé en WebAssembly.
