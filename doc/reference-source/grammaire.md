# Grammaire et langage

## Présentation

Tout langage a une syntaxe grâce à laquelle il peut contenir des informations.

Contrairement à ce qu'on pourrait croire à priori, le GOTO++ possède une syntaxe. Etrangère à l'esprit borné d'un petit programmeur formé au Visual Basic, (ou pire, au Java) mais tout à fait adaptée au cerveau d'un gourou qui programmait en assembleur MIPS quand il était petit.

Dans ce qui suit, de nombreux exemples seront présentés, pour les comprendre il est nécessaire de savoir que GOTO indique un commentaire : tout le reste de la ligne est ignoré. De plus `GOTOPRINT` affiche la valeur de la dernière variable modifiée par un =.

Par exemple :

```gotopp
J=*(5)
GOTOPRINT()
```

Dans cet exemple, la première affecte une valeur à J, qui vaudra alors 5 (la notation *(5) est celle d'un nombre entier). `GOTOPRINT` affiche cette même valeur, les parenthèses servant à exécuter la fonction (ce qui la différencie ainsi de J : le compilateur saura que J n'est pas une fonction).

## Notions de base

Les instructions sont placées à raison d'une par ligne. Si on veut qu'une instruction se continue sur plusieurs lignes, on rajoute ^ en fin de ligne.

On peut placer des commentaires. Soit en mettant GOTO, auquel cas tout est ignoré jusqu'à la fin de la ligne, soit en mettant #!, auquel cas tout est ignoré jusqu'à ce qu'on rencontre !#, sur la même ligne ou sur une ligne suivante.

Les mots-clefs, les fonctions, les variables, etc. sont constitués de lettres uniquement (pas de chiffres). Le fait que ces lettres soient minuscule ou majuscule est important : ainsi MachiN n'est pas la même chose que mACHIN.

Les fonctions sont appelées en les faisant suivre d'une (. On referme à l'aide d'une autre parenthèse. Quand la priorité le permet, on n'est pas obligé de mettre les paramètres de la fonction entre les parenthèses, le tout est qu'ils suivent la parenthèses ouvrante.

Les mots-clefs ne doivent pas être suivis de parenthèses.

Pour prendre la valeur d'une variable, on la fait précéder du signe &.

Pour regrouper des expressions, on utilise } et {. Par exemple :

```gotopp
GOTOPRINTDUTEXTE() }*(3) + *(5){ *(6)
GOTO Affiche 6 et 8.
```

Remarquez que si dans l'exemple précédent les accolades n'étaient pas là, l'opération + se ferait entre 5 et 6 pour des raisons de priorité. Les opérateurs prennent en priorité leurs arguments à droite, c'est uniquement si ils n'ont pas suffisemment de paramètres disponibles à droite qu'ils prennent leurs paramètres à leur gauche.

Ainsi les opérations suivantes sont toutes équivalentes :

```gotopp
GOTOPRINTDUTEXTE() + *(2) *(3) *(5)
GOTOPRINTDUTEXTE() *(2) + *(3) *(5)
GOTOPRINTDUTEXTE() *(2) *(3) + *(5)
GOTOPRINTDUTEXTE() *(2) *(3) *(5) +
GOTO Affiche à chaque fois 8 et 2.
```

La même écriture postfixée peut être utilisée dans une affectation :

```gotopp
resultat=*(3) *(2) +
GOTOPRINTDUTEXTE(&resultat)
GOTO Affiche 5.
```

Notez que comme les + sont prioritaires sur les fonctions telles que `GOTOPRINTDUTEXTE`, les additions sont effectuées avant l'affichage, ce qui explique qu'il n'est pas nécessaires de mettre les arguments entre les parenthèses, il suffit qu'ils soient après la parenthèse ouvrante.

## Types

Il existe un grand nombre de types de variables.

## Variables dynamiques et variables typées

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

## Entiers

Les entiers sont des nombres entiers positif ou négatifs. On les place dans le code en utilisant la syntaxe *(...) où ... est une suite de lettres ou de chiffres, éventuellement précédés d'un signe -.

```gotopp
J=*(3)+*(5)
GOTOPRINT() GOTO Affiche 8
```

## Chances

Les chances sont des nombres à virgules. On les note d'un ? suivi éventuellement d'un signe -, puis de chiffres, éventuellement d'une virgule et encore de chiffres. On peut même rajouter un exposant, éventuellement précédé d'un -. On indique cet exposant en le séparant du reste du nombre avec ê ou Ê.

```gotopp
J=?-90,5 + ?2ê-18
```

## Caractère

Un caractère c'est une lettre, un signe de ponctuation, un chiffre... On les note avec *`...' où ... est le caractère en question. Notez que le délimiteur de gauche est un accent grave et que le délimiteur de droite est une apostrophe.

```gotopp
J=*`a'
```

## Caractère de contrôle

On peut également donner des constantes de caractères qui ne sont pas imprimables. Pour ce faire on met un point virgule puis éventuellement une lettre ou un chiffre. En l'absence d'une lettre ou d'un chiffre, on considère que c'est un retour à la ligne.

| Caractère | Signification |
| --- | --- |
| n | Ligne suivante |
| r | Début de ligne |
| t | Tabulation |
| 0 | Caractère nul |

## Chaîne de caractères

Les chaînes de caractères sont des chaînes de caractères. Difficile d'être plus clair. Elles permettent de stocker du texte. Elles commencent par « et se terminent par ». Par exemple :

```gotopp
J=«Ceci est du texte»
```

Les chaînes de caractères peuvent s'étendre sur plusieurs lignes, il peut y avoir n'importe quoi entre « et ». Pour insérer un » faites-le précéder d'un point-virgule.

Vous pouvez mettre des caractères de contrôle directement dans la chaîne. Pour insérer un point virgule, doublez-le.

```gotopp
J=«Un exemple avec une tabulation ;t et un retour à la ligne ;n et un point virgule
;;.»
```

## Etiquettes

Les étiquettes permettent de marquer la position de morceaux de code. En règle générale, les lignes sont exécutées de haut en bas mais à l'aide de commandes telles que `GOTOGOTO` ou `GOTOPASMALIN` il est possible de se rendre directement à une autre étiquette (qu'elle se situe avant ou après).

Les étiquettes doivent se trouver au début d'une ligne et son notées à l'aide d'un § suivi de lettres et de chiffres. Ces lettres et ces chiffres sont transformés en un nombre, qui doit être unique.

Pour faire référence à une étiquette globale on met un % suivi de son nom.

```gotopp
GOTO Etape 1
GOTOPASMALIN %2
§1 GOTO Etape 3
GOTOFIN

§2 GOTO Etape 2
GOTOPASMALIN %1
```

Optionnellement, une étiquette peut être suivie de :ASV. Toutes les lignes suivantes jusqu'à `APLUS` forment un bloc local. Toutes les variables déclarées dans un bloc local sont des variables locales, c'est à dire qu'on ne peut pas y accéder depuis l'extérieur du bloc. Toutes les étiquettes déclarées dans un bloc local sont des étiquettes locales.

Pour faire référence à une étiquette locale, on met deux % suivis de son nom.

Pour déclarer une variable locale, on met `pingouin` suivi de son nom. On peut aussi utiliser un nom de troupeau suivi de son nom.

Il est fortement déconseillé de se rendre à une étiquette de ce type en utilisant autre chose que l'appel direct d'étiquettes ou un `GOTOCHEPA`. L'appel direct consiste à mettre directement le nom de l'étiquette suivi de parenthèses. Quand l'exécution en arrive à `APLUS`, le programme reprend où il en était avant d'arriver à l'étiquette. On peut aussi utiliser `REGOTO` pour revenir à partir de n'importe quel point du bloc.

```gotopp
a=*(1)
GOTO Etape 1
%truc()
GOTO Etape 5
GOTOPRINTDUTEXTE() &a GOTO Affiche 1
GOTOFIN

§truc:ASV
	GOTO Etape 2
	pingouin a GOTO Cette variable est locale
	GOTOPASMALIN %%2
§1	GOTO Etape 4
	REGOTO
§2	GOTO Etape 3
	a=*(5)
	GOTOPASMALIN %%1
APLUS
```

Après ASV il est également possible d'ajouter des paramètres entre parenthèses. Ces paramètres prendront la valeur de ce qui a été mis entre parenthèses lors de l'appel direct.

Un paramètre peut être typé en ajoutant `zap` puis le type après son nom. Cette forme est disponible pour les fonctions normales, les bergers et les machines à pingouins. Le compilateur vérifie les arguments dont il connaît le type et donne au paramètre son type déclaré dans le corps de la fonction.

Plusieurs fonctions peuvent porter la même étiquette si leurs signatures sont différentes. L'appel choisit la surcharge d'après le nombre et les types des arguments ; une absence de correspondance ou plusieurs correspondances provoquent une erreur de compilation.

```gotopp
result=%double(*(4))
GOTOPRINTDUTEXTE(&result)
GOTOFIN

§double:ASV(value zap entier)
REGOTO &value + &value
APLUS
```

```gotopp
GOTOPRINTDUTEXTE(%presenter(*(12)))
GOTOPRINTDUTEXTE(%presenter(«texte»))
GOTOFIN
§presenter:ASV(value zap entier)
REGOTO «entier»
APLUS
§presenter:ASV(value zap chaine)
REGOTO «chaine»
APLUS
```

De plus, il est possible de mettre une valeur après le `REGOTO`, qui sera renvoyée par l'appel direct ou le `GOTOCHEPA`.

```gotopp
J=%truc(*(3))
GOTOPRINT() GOTO Affiche 9
GOTOFIN

§truc:ASV(x)
	REGOTO &x MULTIPLICATION dup
APLUS
```

## Troupeaux

Les troupeaux permettent de regrouper plusieurs pingouins. On distingue deux types de troupeaux : les troupeaux de pingouins anonymes et les troupeaux de pingouins déclarés.

## Troupeaux de pingouins anonymes

Un troupeau anonyme peut être créé directement dans une variable en listant ses pingouins. La forme en bloc est :

```gotopp
UnTroupeau = troupeau
  pingouin a
  pingouin b
fintroupeau
```

Pour une déclaration courte, `avec` sépare les pingouins :

```gotopp
UnTroupeau = pingouin a avec pingouin b
```

Dans les deux cas, `UnTroupeau` est un pingouin dynamique dont les propriétés `a` et `b` sont initialisées à zéro.

Toute variable est potentiellement un troupeau de pingouins. Si vous la considérez en tant que tel, alors ce sera un troupeau de pingouins. Pour accéder à un pingouin du troupeau, il suffit de donner son numéro entre < et > (le premier pingouin a le numéro 0). Exemple :

```gotopp
J=*(3) GOTO Là J est un entier
J<*(3)>=*(5) GOTO Maintenant J est un troupeau
GOTO Le quatrième pingouin vaut 5
Z=&J<*(3)>
GOTO Z vaut à présent 5
Z=&J<*(2)+*(1)>
GOTO Là aussi...
```

## Troupeaux de pingouins déclarés

Pour déclarer un troupeau de pingouin, il faut utiliser le mot-clef `troupeau`. On donne ensuite le nom de tous les pingouins, dans l'ordre.

Plutôt qu'un long discours, donnons un exemple, dans lequel on définit un type de troupeau nommé Machin.

```gotopp
troupeau Machin
	pingouin Jules
	pingouin Gustave
	pingouin Bertrand
fintroupeau
```

Autrement dit, on écrit sur chaque ligne `pingouin` puis le nom du pingouin. Quand on a fini la description on met une ligne avec écrit `fintroupeau`.

Ensuite il faut déclarer que la variable est un troupeau de type Machin (on peut avoir autant de troupeaux du même type que l'on souhaite). Pour cela on met le nom du type de troupeau suivis du nom de la variable. Par exemple :

```gotopp
Machin MonTroupeau
```

Pour accéder à un pingouin du troupeau, on peut faire comme au paragraphe précédent, en utilisant le numéro du pingouin, mais évidemment c'est sans intérêt. Tout le truc c'est qu'à présent on peut accéder à un pingouin particulier en utilisant son nom : pour cela on met le nom du troupeau, le symbole @ puis enfin le nom du pingouin. Par exemple :

```gotopp
MonTroupeau@Bertrand=*(5)
GOTOPRINTDUTEXTE() ; &MonTroupeau@Bertrand
GOTO ... ce qui affiche 5.
```

Mais ce n'est pas si simple. D'abord on peut très bien mettre des troupeaux dans d'autres troupeaux, en mettant le nom du troupeau à la place de `pingouin`. Par exemple :

```gotopp
troupeau GrandTroupeau
	pingouin Lechef
	Machin Lesvieux
	Machin Lesjeunes
	pingouin Lesouschef
fintroupeau

GrandTroupeau GT
GT@Lesvieux@Bertrand=*(5)
```

## Troupeau anonyme de troupeaux déclarés

Mais là ne s'arrêtent pas là les possibilités incroyables du GOTO++ car il est tout à fait possible de mettre dans une variable un troupeau anonyme de troupeaux déclarés. Ou des troupeaux déclarés dans des troupeaux anonymes de troupeaux anonymes. Ou... Pour cela on utilise <> qu'on rajoute autant de fois que nécessaire après le nom de la variable quand on la déclare :

```gotopp
Machin TroupeauDeTroupeauxDeTroupeaux<><>
TroupeauDeTroupeauxDeTroupeaux<*(1)><*(18)>@Bertrand=*(5)
```

Et bien sûr il est tout à fait possible de mettre ces troupeaux anonymes dans des troupeaux déclarés :

```gotopp
troupeau Complique
	Machin Troupeau<>
	pingouin Charles
fintroupeau

Complique Aie<>
Aie<*(2)>@Troupeau<*(5)>@Bertrand=*(5)
```

## Machines à pingouins

Les déclarations explicites `NomDuTroupeau variable` donnent à la variable un type connu. Le compilateur vérifie alors les propriétés et les machines déclarées par ce troupeau, ainsi que le nombre de paramètres des machines dont la fonction est définie. Une propriété inexistante, une machine inconnue ou une affectation entre deux types de troupeau incompatibles provoque une erreur de compilation.

### Vérifier le type d'un pingouin avec GOTOZAP

`GOTOZAP Type variable` ouvre un bloc qui n'est exécuté que si `variable` est une `colonie` contenant toutes les propriétés déclarées dans le troupeau `Type`. Dans le bloc, l'analyseur considère la variable comme étant de ce type : les propriétés et machines du troupeau sont alors vérifiées à la compilation. `PAZ` ferme le bloc.

```gotopp
troupeau Personne
    pingouin nom
    pingouin age
fintroupeau

colonie! candidat
candidat[«nom»]=«Ada»
candidat[«age»]=*(37)
GOTOZAP Personne candidat
    GOTOPRINTDUTEXTE(candidat@nom)
    candidat@age=*(38)
PAZ
```

Le test sans `!` est structurel : les valeurs des propriétés restent des pingouins dynamiques. Une propriété manquante fait simplement sauter le bloc.

Avec `GOTOZAP Type! variable`, le test utilise le type CLR réel de la valeur. Le bloc s'exécute si l'objet est de ce type, dérive de ce type ou implémente l'interface CLR indiquée. Ce mode convient notamment aux classes et interfaces CLR enregistrées auprès du runtime ; dans le bloc, la variable est analysée comme `Type`.

```text
GOTOZAP IDisposable! ressource
    ressource@Dispose()
PAZ
```

Le CLR décide alors si `ressource` implémente `IDisposable`. Le nom de type doit être exposé au runtime par un module ou un hôte .NET. `GOTOZAP` et `PAZ` peuvent être imbriqués.

La syntaxe `Interface = TypeA ou TypeB` crée une interface structurelle contenant les propriétés publiques communes aux deux types (même nom et même type) et leurs méthodes communes. Les deux types, ainsi que leurs éventuelles interfaces sources, sont compatibles avec l'interface créée. On peut déclarer une variable de cette interface avec `Interface! variable`, puis lui affecter une instance de l'un des types sources. Une interface créée ainsi ne s'instancie pas directement.

Les variables créées par affectation sans déclaration de type restent des pingouins dynamiques : elles conservent le comportement souple historique de GOTO++, proche des objets JavaScript. Un pingouin d'un troupeau peut notamment contenir une étiquette de fonction et être appelé comme une machine, sans vérification statique de cette fonction.

Une propriété d'un troupeau est publique par défaut. Pour la rendre privée, préfixez sa déclaration par `:#`; pour la rendre protégée, utilisez `:|`. Une propriété privée est accessible depuis les machines à pingouins du troupeau qui la déclare. Une propriété protégée est également accessible depuis les troupeaux qui en héritent. Les accès connus grâce au type statique sont vérifiés par le compilateur.

```gotopp
troupeau Compte
:# entier! solde
:| chaine! titulaire
entier! numero
fintroupeau
```

Ici, `solde` est privé, `titulaire` est protégé et `numero` est public.

Pour déclarer une instance d'un type CLR exposé à l'interpréteur, on place `!` entre le nom du type et celui de la variable : `TypeCLR ! objet`. Des arguments de constructeur peuvent suivre le nom de la variable entre parenthèses. Le compilateur vérifie alors les propriétés, les méthodes, les constructeurs et les types d'arguments connus. L'hôte doit référencer l'assembly et enregistrer le type CLR avant la compilation.

Un troupeau déclaré dans le programme peut aussi être instancié avec cette notation : `MonTroupeau ! objet`. Le compilateur crée alors son symbole de type à partir de la déclaration `troupeau MonTroupeau`, et vérifie l'instance comme une variable typée. Le namespace de ce type est dérivé du fichier source : pour `bonjour.gpp`, il est `bonjour`; dans un projet, les dossiers depuis celui qui contient `majeur.yml` sont ajoutés au namespace, précédés du nom de ce dossier. Ainsi `blabla/tututu/bonjour.gpp` dans un projet situé dans `blabla` définit `blabla.tututu.bonjour.MonTroupeau`.

Les correspondances CLR des types scalaires prédéfinis sont détaillées dans la [référence des types](../../reference/types.md). `pingouin` conserve le comportement dynamique de GOTO++. Le mot-clef `bush`, également écrit `deubeulyou`, déclare une constante ; voir les [constantes bush](../trucs-avances/constantes-bush.md).

GOTO++ mérite son nom acquis de fière lutte de langage objet grâce à certaines particularités.

La première est qu'il est possible de rajouter des machines à pingouins dans un troupeau. En gros ce sont des fonctions qui agissent directement sur les pingouins du troupeau. Pour ce faire il faut rajouter le mot-clef `machineapingouins` dans la déclaration du troupeau, suivis de son nom. Ce nom, accolé au nom du type de troupeau, sera une étiquette qui pourra être la cible d'un appel de fonction qui est particulier car la fonction peut directement accéder aux pingouins membre du troupeau. Comme ce n'est pas clair, voici un exemple :

```gotopp
troupeau MonTroupeau
	pingouin Albert
	pingouin Bertrand
	machineapingouins Glagla
fintroupeau

MonTroupeau J
J@Albert=*(2)
J@Bertrand=*(1)
J@Glagla(*(3))
GOTOPRINTDUTEXTE() ; J@Albert GOTO Affiche 5
GOTOFIN

§Glagla:ASV(a):MonTroupeau
	Albert=+&a
	Bertrand=+&a
APLUS
```

Vous avez sûrement remarqué qu'il faut rajouter : puis le nom du troupeau après le mot-clef ASV de la fonction.

Le corps d'une machine peut aussi être écrit directement dans le troupeau. La forme `nom:ASV(paramètres)` définit la machine `nom`; son corps se termine par `APLUS`. Chaque paramètre peut être typé sous la forme `nom zap Type`.

Les méthodes définies avec des étiquettes peuvent aussi être surchargées. Elles sont distinguées par leurs paramètres typés et par le troupeau qui les déclare. Deux méthodes de même nom provenant de deux classes composées par `et` restent donc distinctes.

```gotopp
troupeau MonTroupeau
    pingouin valeur
    machineapingouin:ASV(nouvelleValeur)
        valeur = &nouvelleValeur
    APLUS
fintroupeau

MonTroupeau instance
instance@machineapingouin(*(5))
GOTOPRINTDUTEXTE(&instance@valeur)
```

Remarquez qu'un pingouin peut être transformé en machine à pingouin. C'est cruel, mais utile. Pour cela rajouter un pingouin dans la structure puis affectez lui une étiquette. Par exemple :

```gotopp
troupeau MonTroupeau
	pingouin Albert
	pingouin Bertrand
	pingouin Glagla
fintroupeau

MonTroupeau Bof
Bof@Glagla=%3MonTroupeau
Bof@Glagla(*(5))
GOTOFIN

§3:ASV(x):MonTroupeau
	Albert=&x
	Bertrand=&x
APLUS
```

## Dérivation de troupeau

Un troupeau peut être vilement copié sur un autre troupeau, vous lui rajoutez simplement de nouveaux pingouins. Pour cela après le nom du type de troupeau, rajoutez : puis le nom du type de troupeau de base.

```gotopp
troupeau Test:MonTroupeau
	pingouin Gerard
fintroupeau

Test Arg
Arg@Albert=*(5)
Arg@Gerard=*(6)
```

## Berger

Cerise sur le gâteau au pingouin, une machine à troupeau peut être appelée lors de la déclaration d'une variable comme étant de ce type de troupeau. Pour cela rajoutez `berger` n'importe où dans la définition du troupeau. La méthode 0NomDuTroupeau sera automatiquement appelée à l'endroit où vous déclarez la variable.

Une interface ne peut pas être instanciée directement. Pour créer explicitement une instance, utilisez `BEBE Type(...)`; si un berger est défini, il est appelé. Les parenthèses sont facultatives sans argument. Les arguments peuvent aussi être placés avant `BEBE`; ils sont alors transmis au berger. Cette expression peut être utilisée partout où une valeur est attendue.

```gotopp
troupeau Nombre
    pingouin valeur
    berger
fintroupeau
§0Nombre:ASV(x):Nombre
    valeur=&x
APLUS
Nombre avecParametre = BEBE Nombre(*(2))
Nombre parametreAvant = *(3) BEBE Nombre()
GOTOPRINTDUTEXTE(&avecParametre@valeur)
GOTOPRINTDUTEXTE(&parametreAvant@valeur)
```

Sans parenthèses, `BEBE Type` est équivalent à `BEBE Type()` lorsque le berger ne prend aucun paramètre.

```gotopp
troupeau Vide
    pingouin valeur
fintroupeau
Vide sansParentheses = BEBE Vide
Vide avecParentheses = BEBE Vide()
```

```gotopp
troupeau Glop
	pingouin Youpi
	berger
fintroupeau

Glop Z
GOTO Z@Youpi vaut à présent 3.
GOTOFIN

§0:ASV:Glop
	Youpi=*(3)
APLUS
```

Le berger peut également être défini dans le troupeau avec `berger:ASV`. Il peut recevoir des paramètres, éventuellement typés avec la forme `nom zap Type`. Le corps est terminé par `APLUS`.

```gotopp
troupeau Glop
    pingouin valeur
    berger:ASV(initial zap entier)
        valeur = initial
    APLUS
fintroupeau

Glop instance
GOTOPRINTDUTEXTE(&instance@valeur)
```

## Pingouins givré

Un pingouin givré est partagé par tous les troupeaux d'un même type. Pour dire qu'un pingouin d'un type de troupeau est givré, il faut rajouter `GIVRE` avant son nom.

```gotopp
troupeau Glop
	pingouin GIVRE Albert
fintroupeau

Glop Blub
Blub@Albert=*(10)
Glob Blob
GOTOPRINTDUTEXTE() ; &Blob@Albert
GOTO Affiche 10
```

Une machine à pingouin peut être givrée elle aussi, auquel cas elle ne peut accéder qu'aux pingouins givrés. Il faut également rajouter le mot-clef `GIVRE` avant son nom.

```gotopp
troupeau Glop
	pingouin GIVRE Albert
	machineapingouins GIVRE Multiplicatrice
fintroupeau

Glop Blub
Blub@Albert=*(10)
Glob Blob
Blob@Multiplicatrice()
GOTO Affiche 10
GOTOFIN

Multiplicatrice:ASV:Glop
	GOTOPRINTDUTEXTE() ; &Albert
APLUS
```

Le berger peut aussi être givré : il est alors appelé à l'endroit où le troupeau est défini.

Vous pouvez rajouter le mot-clef `GIVRE` directement avant le nom du type de troupeau, auquel cas tous les pingouins, toutes les machines à pingouin et l'éventuel berger seront givrés.

Remarque : il est aussi possible d'accéder à un pingouin givré ou à une machine à pingouin givrée en remplaçant le nom du troupeau par le nom du type de troupeau. Ainsi dans l'exemple précédent on aurait pu mettre Glop@Multiplicatrice à la place de Blob@Multiplicatrice.

## Tables de hachage

Les tables de hachage servent à hacher des pingouins, dans le jargon du GOTO++ (ce n'est pas à prendre au sens propre). Autrement dit, cela permet de créer un troupeau de pingouins où l'on associe dynamiquement un pingouin à une étiquette texte. Pour créer un dictionnaire, en quelque sorte.

La notation utilisée ressemble à celle d'un troupeau anonyme, mis à part que les indices sont entre crochets et que ces indices doivent être du texte.

```gotopp
J[«Albert»]=«vert»
J[«Bertrand»]=«rouge à pois bleus»
GOTOPRINTDUTEXTE() ; &J[«Bertrand»] «Bertrand est un pingouin »
GOTO Affiche Bertrand est un pingouin rouge à pois bleus.
```

Remarquez qu'à partir d'une référence, on peut non seulement accéder à la valeur mais aussi à la clef (la clef c'est l'indice d'une table de hachage, Bertrand ou Albert dans l'exemple précédent). Pour cela on utilise l'opérateur `"`.

```gotopp
Z=J[«Albert»]
GOTOPRINTDUTEXTE() ; &Z" « est un pingouin » &Z#
```

Pour parcourir les différents éléments d'une table de hachage on utilise l'opérateur `++`. Pour se placer sur le premier élément de la table on utilise la fonction `PremierPingouin`.

```gotopp
Z=PremierPingouin(J)
Taille=tailleenlongueur J
§1	GOTOPRINTDUTEXTE() ; &Z" « est un pingouin » &Z#
	Taille=-*(1)
	Z=&Z++*(1)
GOTONONNULPOURLESNULS %1 &Taille
```

## Interfaces communes

`Interface = TypeA ou TypeB` déclare une interface structurelle à partir de deux types déjà connus. Elle expose les propriétés publiques présentes dans les deux types avec le même type GOTO++, ainsi que leurs méthodes communes avec des signatures compatibles. Les propriétés privées et protégées ne font pas partie du contrat.

Pour composer deux classes, utilisez `Nom = Base et Autre`. Le nouveau troupeau est une classe qui dérive de `Base` et reprend les propriétés et méthodes de `Autre`. Les deux noms doivent désigner des classes de troupeaux : une interface créée avec `ou` ne peut être placée de part et d'autre de `et`. Des propriétés homonymes doivent avoir le même type. Les méthodes sont conservées séparément selon leur signature et leur type déclarant ; des méthodes homonymes peuvent donc coexister et un appel typé choisit la signature compatible.

```gotopp
troupeau B
    pingouin deB
    machineapingouins Afficher
fintroupeau
troupeau C
    pingouin deC
    machineapingouins Afficher
fintroupeau
A = B et C
A valeur
valeur@Afficher(*(7))
valeur@Afficher(«ok»)
GOTOPRINTDUTEXTE(&valeur@deB)
GOTOPRINTDUTEXTE(&valeur@deC)
GOTOFIN
§Afficher:ASV(contenu zap entier):B
deB=contenu
APLUS
§Afficher:ASV(contenu zap chaine):C
deC=contenu
APLUS
```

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

## Les modules

Les modules rajoutent des fonctions à l'interpréteur GOTO++. Pour charger un module, il faut utiliser l'instruction `GOTOMODULE`.

Ces modules contiennent essentiellement des types de troupeaux proposant des machines à pingouins.

## Trucs avancés

## Probabilité de sauter une ligne

Pour qu'une ligne ait une certaine probabilité de ne pas être exécutée, rajouter ! immédiatemment suivi de chiffres. Ces chiffres sont la probabilité en pourcentage que la ligne ne soit pas exécutée.

```gotopp
!25 GOTOPRINTDUTEXTE() «Trois chances sur quatre d'être affiché»
!75 GOTOPRINTDUTEXTE() «Une chance sur quatre d'être affiché»
```

## Changement de type de troupeau

Vous pouvez indiquer le type d'un troupeau existant en rajoutant le mot-clef `zap` après le type de troupeau.

```gotopp
troupeau Essai
	pingouin a
fintroupeau

i<*(0)>=*(10)
Essai zap i
GOTOPRINTDUTEXTE() ; &i@a
GOTO Affiche 10
```

## Numéro d'une propriété

La syntaxe Classe^^Propriété permet de connaître le numéro de la propriété.

```gotopp
troupeau Test
	pingouin a
	pingouin b
fintroupeau

Test t
t@a=*(4)
GOTOPRINTDUTEXTE(;&t<Test^^a>) GOTO Affiche 4
```

## Machins en vrac

Quand on déclare une variable, on peut l'initialiser :

```gotopp
pingouin a=*(5)
```

Il y a quelques classes par défaut : entier, chaine, chances...

Les variables locales peuvent être aussi bien locales à des fonctions qu'à des boucles, des AUTOGOTOZ, etc.

## Constantes bush

`bush` déclare une constante dont l'expression entière est évaluée à la compilation. `deubeulyou` est un alias de `bush`.

Les opérations `+`, `-`, `*` et `:` (division entière) sont acceptées entre littéraux entiers :

```gotopp
bush REPONSE = *(40) + *(2)
deubeulyou AUTREREPONSE = *(6) + *(7)
GOTOPRINTDUTEXTE() REPONSE AUTREREPONSE
```

Le compilateur remplace les usages des constantes par leurs valeurs ; une constante ne peut pas être réaffectée. Les expressions contenant une variable, une fonction ou un nombre à virgule ne sont pas des constantes entières calculables.

## Les expressions régulières

Les expressions régulières sont reprises telles quelles du Perl, ce qui est en quelque sorte une marque de respect pour elles. Elles servent à repérer des motifs complexes dans du texte.

## Création

Les expressions régulières sont des valeurs scalaires, semblables aux entiers ou aux chaînes de caractères. Vous pouvez entrer directement une expression régulière constante en la faisant commencer par le symbole ^ suivi d'un délimiteur quelconque. Ce délimiteur indiquera également la fin de l'expression régulière. Par exemple, si on choisit le délimiteur / on écrira :

```gotopp
a=^/abc/
```

Vous pouvez également créer une expression régulière à partir d'une chaîne de caractère en utilisant la fonction TuerOgre@Compiler() (TuerOgre est un type de troupeau et Compiler est une machine à pingouin givrée). Exemple :

```gotopp
a=TuerOgre@Compiler(«abc»)
```

## Utilisation

L'expression régulière peut être utilisée dans les fonctions `OUQUILESTLETEXTE` et `bananasplit` à la place du motif.

## Syntaxe

Les expressions régulières du GOTO++ sont basées sur le code de Henry Spencer. Quelques possibilités y ont été rajoutées, mais on est loin de pouvoir faire tout ce qu'on peut faire en Perl.

### Classes de caractères

Vous pouvez utiliser des classes de caractères, genre [a-z02-9], qui signifie « un caractère entre a et z ou un 0 ou un caractère entre 2 et 9 ». Vous pouvez aussi utiliser sa négation, en rajoutant au début un ^, genre [^a-z02-9].

### Parenthèses

Vous pouvez mettre des bidules entre parenthèses, et séparer plusieurs choix avec |. Par exemple (abc|def|ghi) signifie « abc ou def ou ghi ». En plus la machine d'expression régulière se rappelera de ce qui correspond au machin entre parenthèses et vous pourrez y faire référence par la suite en utilisant un numéro de 1 à 9.

- soit dans l'expression régulière elle-même avec \1 à \9 ;
- soit en dehors de l'expression régulière avec la machine à pingouin givrée Valeur de TuerOgre, à laquelle il faut passer le numéro des parenthèses en paramètre.

```gotopp
a=^/([a-z][a-z])\1/
GOTO Cette expression régulière repère deux paires identiques de lettres
GOTO qui se suivent genre «bfbf».
OUQUILESTLETEXTE(«azertrty» &a)
GOTOPRINTDUTEXTE(;TuerOgre@Valeur(*(1))) GOTO Affiche rt
```

### Répétitions

Vous pouvez indiquer qu'un motif (un caractère, un truc entre parenthèses ou une classe de caractères) se répète. Si vous mettez +, il se répète une ou plusieurs fois, si vous mettez *, soit il est absent soit il se répète une ou plusieurs fois. Enfin le ? indique que le motif est optionnel.

```gotopp
^/ab?c/ GOTO OK pour machin et abcdef
^/(ab)+/ GOTO OK pour abababab
^/ab*c/ GOTO OK pour machin et zabbbbc
```

### Caractères spéciaux

Ils commencent par \.

- \t est la tabulation ;
- \n est la nouvelle ligne ;
- \r est le retour chariot ;
- \\ est \ ;
- \0 est le caractère nul ;

Il y a aussi les classes de caractères :

- \w est équivalent à [0-9a-z_] ;
- \W est équivalent à [^0-9a-z_] ;
- \s est équivalent à [\n\r\t ] ;
- \S est équivalent à [^\n\r\t ] ;
- \d est équivalent à [0-9] ;
- \D est équivalent à [^0-9].
