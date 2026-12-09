# Site Web GOTO++

Site statique Blazor WebAssembly pour GOTO++, composé d'une page de présentation, d'un playground interactif, d'actualités historiques et des pages de documentation. Le compilateur, l'interpréteur et le rendu Markdown s'exécutent côté navigateur.

## Lancer en local

Depuis la racine du dépôt :

```powershell
dotnet run --project GotoSharp.Website
```

Routes principales : `/` pour l'accueil, `/playground` pour exécuter du GOTO++ et `/documentation` pour consulter les guides. Les pages Markdown sont prises directement de `doc/markdown` et embarquées dans le site à la compilation.

## Générer le site statique

```powershell
dotnet publish GotoSharp.Website -c Release
```

Les fichiers à héberger se trouvent dans `GotoSharp.Website/bin/Release/net10.0/publish/wwwroot`. Configurez l'hébergement statique pour renvoyer `index.html` pour les routes de l'application.

Le playground ne peut pas reproduire les accès natifs au système hôte : commandes shell, fichiers arbitraires, sockets `chaussette` et contrôle du terminal. `ENTRETONTEXTE`, `ENTRETONTEXTEFURTIF` et `TapeUneTouche` consomment les lignes du champ d'entrée du playground.
