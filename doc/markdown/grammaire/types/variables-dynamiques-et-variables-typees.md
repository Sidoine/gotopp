# Variables dynamiques et variables typées

Les variables ordinaires gardent le comportement dynamique de GOTO++. Par exemple, `x = *(3)` crée une valeur dynamique ; cette déclaration ne fixe pas `x` au type CLR `Int32`.

Le `!` fixe le type CLR de la variable :

```gotopp
entier! compteur
compteur = *(3)
```

`compteur` est alors un `System.Int32`. Une affectation incompatible, comme lui donner une chaîne, est signalée par le compilateur lorsqu'elle peut être déterminée statiquement. La [référence des types prédéfinis](../../reference/types.md) donne la correspondance complète avec les types CLR.

Une `colonie` peut être indexée avec une chaîne. Elle conserve le comportement dynamique des pingouins dans ses valeurs :

```gotopp
colonie! habitants
habitants<«berger»> = «Médor»
GOTOPRINTDUTEXTE(&habitants<«berger»>)
```

Une expression `%etiquette` produit une `machineapingouin`. Elle référence le point de départ de l'étiquette dans le programme compilé ; les instructions de saut historiques continuent d'accepter ces références :

```gotopp
machineapingouin! depart
depart = %suite
GOTOFIN
§suite GOTOFIN
```

Les types définis par le programme s'utilisent aussi avec `!`. La définition du troupeau devient alors un type GOTO++ vérifié par le compilateur :

```gotopp
troupeau Compteur
  entier! valeur
fintroupeau

Compteur! monCompteur
```

Les déclarations de troupeaux, leurs propriétés et l'héritage sont décrits dans les pages suivantes.
