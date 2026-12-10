# Types prédéfinis

GotoSharp fournit les noms de types suivants. Ils peuvent servir à déclarer une variable typée avec `!`, auquel cas la valeur est représentée par le type CLR indiqué et le compilateur vérifie les affectations et les appels connus.

| Type GOTO++ | Type CLR | Usage |
| --- | --- | --- |
| `pingouin` | Valeur dynamique GOTO++ | Type dynamique historique. Les valeurs peuvent changer de nature au cours de l'exécution ; `pingouin` n'est pas un alias de `System.Object`. |
| `entier` | `System.Int32` | Nombre entier signé sur 32 bits. |
| `chances` | `System.Double` | Valeur numérique utilisée notamment pour représenter des chances. |
| `booleen` | `System.Boolean` | Valeur logique `true` ou `false`. |
| `chaine` | `System.String` | Texte. |
| `caractere` | `System.Char` | Un caractère Unicode. |
| `colonie` | `GotoPP.Colonie` | Table de hachage dont les clés sont des chaînes et les valeurs des pingouins. |
| `machineapingouin` | `GotoPP.MachineApingouin` | Référence vers une étiquette et le programme compilé qui contient sa suite d'opcodes. |

## Variables dynamiques et variables typées

Les variables ordinaires gardent le comportement dynamique de GOTO++. Par exemple, `x = *(3)` crée une valeur dynamique ; cette déclaration ne fixe pas `x` au type CLR `Int32`.

Le `!` fixe le type CLR de la variable :

```gotopp
entier! compteur
compteur = *(3)
```

`compteur` est alors un `System.Int32`. Une affectation incompatible, comme lui donner une chaîne, est signalée par le compilateur lorsqu'elle peut être déterminée statiquement.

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

Voir la [grammaire et le langage](grammaire.md) pour les déclarations de troupeaux, les propriétés et l'héritage.

## Interfaces communes

`Interface = TypeA ou TypeB` déclare une interface structurelle à partir de deux types déjà connus. Elle expose les propriétés publiques présentes dans les deux types avec le même type GOTO++, ainsi que leurs méthodes communes avec des signatures compatibles. Les propriétés privées et protégées ne font pas partie du contrat.

```gotopp
troupeau Clavier
  chaine! identifiant
  pingouin touche
fintroupeau

troupeau Souris
  chaine! identifiant
  pingouin clic
fintroupeau

Peripherique = Clavier ou Souris
Clavier clavier
Peripherique! peripherique
peripherique = clavier
GOTOPRINTDUTEXTE(&peripherique@identifiant)
```

`Clavier` et `Souris` sont compatibles avec `Peripherique`; une variable typée par l'interface peut donc recevoir l'une ou l'autre. Elle ne peut pas être instanciée directement. Les interfaces produites de cette manière peuvent elles-mêmes être combinées avec `ou`, et la compatibilité se transmet à leurs types sources.

Cette interface est un contrat structurel GOTO++ vérifié par le compilateur, pas un type CLR émis dans un assembly.

## Types fournis par les modules

Les modules standard et les modules chargés par `GOTOMODULE` peuvent fournir leurs propres types. Leur disponibilité dépend du module concerné ; consultez la [référence des fonctions et modules natifs](reference-modules-natifs.md).

## Constantes `bush`

`bush` n'est pas un type. C'est un mot-clef historique de déclaration de constante, également écrit `deubeulyou` dans le legacy. Son expression est évaluée à la compilation et doit produire un entier. Les opérations `+`, `-`, `*` et `:` (division entière) sont acceptées entre littéraux entiers :

```gotopp
bush REPONSE = *(40) + *(2)
GOTOPRINTDUTEXTE() REPONSE
```

Le compilateur remplace les usages de `REPONSE` par sa valeur. Une constante ne peut pas être réaffectée. Une expression contenant une variable, une fonction ou un nombre à virgule n'est pas une constante entière calculable et est refusée.
