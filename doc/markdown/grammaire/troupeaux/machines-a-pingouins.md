# Machines à pingouins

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
