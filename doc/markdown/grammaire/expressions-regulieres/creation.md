# Création

Les expressions régulières sont des valeurs scalaires, semblables aux entiers ou aux chaînes de caractères. Vous pouvez entrer directement une expression régulière constante en la faisant commencer par le symbole ^ suivi d'un délimiteur quelconque. Ce délimiteur indiquera également la fin de l'expression régulière. Par exemple, si on choisit le délimiteur / on écrira :

```gotopp
a=^/abc/
```

Vous pouvez également créer une expression régulière à partir d'une chaîne de caractère en utilisant la fonction TuerOgre@Compiler() (TuerOgre est un type de troupeau et Compiler est une machine à pingouin givrée). Exemple :

```gotopp
a=TuerOgre@Compiler(«abc»)
```
