# Interpréteur GOTO++ en ligne de commande

L’interpréteur actuel est fourni par GotoSharp. Depuis la racine du dépôt, les scripts `gotosharp.ps1`, `gotosharp.cmd` et `gotosharp.sh` le lancent avec `dotnet run`. Ils peuvent être appelés depuis n’importe quel répertoire.

## Utilisation

```text
gotosharp [projet.yml | programme.gpp] [arguments...]
```

- Sans argument, l’interpréteur cherche `majeur.yml` dans le répertoire courant.
- Avec un fichier `.yml` ou `.yaml`, il charge ce projet. Son `point_entree` est relatif au dossier du fichier YAML. Les arguments suivants sont transmis au programme GOTO++.
- Avec un fichier `.gpp`, il compile et exécute directement ce programme. Les arguments suivants lui sont transmis.

Le niveau gourou et la version du langage se configurent dans le fichier projet. Consultez [Projets GOTO++](projets.md) pour le format et les valeurs par défaut.

## Exemples

Depuis un dossier contenant `majeur.yml` :

```powershell
& C:\chemin\vers\gotopp\gotosharp.ps1
```

Pour lancer un projet explicite avec deux arguments :

```powershell
& C:\chemin\vers\gotopp\gotosharp.ps1 .\jeu\majeur.yml joueur1 joueur2
```

Pour lancer directement un programme :

```powershell
& C:\chemin\vers\gotopp\gotosharp.ps1 .\hello.gpp
```

Les erreurs de chargement, de compilation ou d’exécution sont écrites sur la sortie d’erreur et donnent un code de sortie non nul.
