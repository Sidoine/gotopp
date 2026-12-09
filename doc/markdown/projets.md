# Projets GOTO++

Un projet GOTO++ est décrit par un fichier YAML à plat. Le nom conventionnel est `majeur.yml` ; il se trouve à la racine du dossier du projet.

```yaml
point_entree: src/main.gpp
niveaugourou: 0
version: pi
```

Les paramètres sont facultatifs :

| Clé | Valeur par défaut | Rôle |
| --- | --- | --- |
| `point_entree` | `majeur.gpp` | Fichier GOTO++ à compiler, relatif au dossier du YAML. |
| `niveaugourou` | `3` | Niveau du compilateur, de `0` à `3`. Il est appliqué avant le chargement du point d’entrée et de ses bibliothèques. |
| `version` | `pi` | Version du langage. `pi` est la seule version actuellement reconnue. |

Les valeurs peuvent être écrites sans guillemets, entre apostrophes ou entre guillemets doubles. Les commentaires YAML commençant par `#` sont acceptés. Les noms `entrypoint` et `entry_point` sont également acceptés comme alias de `point_entree`.

## Lancer un projet

Depuis un dossier contenant `majeur.yml`, lancez l’interpréteur GOTO++ sans argument :

```powershell
& C:\\chemin\\vers\\gotopp\\gotosharp.ps1
```

Pour choisir un autre fichier projet, passez son chemin ; les arguments suivants deviennent les arguments du programme GOTO++ et sont disponibles dans `parametre` :

```powershell
& C:\\chemin\\vers\\gotopp\\gotosharp.ps1 dossier/projet.yml premier second
```

L’appel direct avec un fichier `.gpp` reste possible : `& C:\\chemin\\vers\\gotopp\\gotosharp.ps1 programme.gpp`. Les lanceurs `gotosharp.cmd` et `gotosharp.sh` sont disponibles pour cmd.exe et les shells POSIX. Si aucun argument n’est fourni et qu’aucun `majeur.yml` n’existe dans le dossier courant, l’interpréteur affiche une erreur.
