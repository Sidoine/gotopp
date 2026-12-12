# Troupeaux et déclarations

### BEBE

Construit une nouvelle instance d'un troupeau déclaré et appelle son berger s'il est défini. Les arguments peuvent être placés entre parenthèses après le type ou avant `BEBE`. Les parenthèses sont facultatives pour un berger sans paramètre. Cette expression sert également à affecter une instance à une variable d'interface; une interface ne s'instancie pas directement.

```gotopp
troupeau Nombre
    pingouin valeur
fintroupeau
Nombre instance = BEBE Nombre
```

### avec

Dans la forme courte `Nom = pingouin a avec pingouin b`, sépare les propriétés déclarées dans un troupeau anonyme.

```gotopp
Coordonnees = pingouin x avec pingouin y
Coordonnees point
point@x=*(3)
point@y=*(4)
```

### et

Dans une déclaration de type, `Nom = Base et Autre` crée une classe dérivée de `Base` qui reprend les propriétés et méthodes de `Autre`. Les deux types doivent être des classes de troupeaux, pas des interfaces. Les méthodes homonymes gardent leur signature et leur type déclarant, ce qui permet de sélectionner celle qui correspond aux arguments typés. Voir [Interfaces communes et composition de classes](../../grammaire/troupeaux/interfaces-communes.md).

```gotopp
troupeau B
    pingouin nom
fintroupeau
troupeau C
    pingouin valeur
fintroupeau
A = B et C
A element
element@nom=«Ada»
element@valeur=*(42)
GOTOPRINTDUTEXTE(&element@nom)
GOTOPRINTDUTEXTE(&element@valeur)
```

### Surcharge des fonctions ASV

Plusieurs fonctions peuvent partager une étiquette lorsqu'elles ont des signatures différentes. `zap` permet de typer les paramètres afin que le compilateur sélectionne la fonction correspondant aux arguments de l'appel. La même résolution s'applique aux méthodes de troupeaux ; leur type déclarant fait aussi partie de leur identité.

```gotopp
GOTOPRINTDUTEXTE(%afficher(*(3)))
GOTOPRINTDUTEXTE(%afficher(«ok»))
GOTOFIN
§afficher:ASV(valeur zap entier)
REGOTO «nombre»
APLUS
§afficher:ASV(valeur zap chaine)
REGOTO «texte»
APLUS
```

### GIVRE

Marque comme partagé un pingouin, une machine ou un troupeau, selon son emplacement dans la déclaration. Voir [les pingouins givrés](../../grammaire/troupeaux/pingouins-givre.md).

```gotopp
troupeau GIVRE Compteur
    entier valeur
fintroupeau
Compteur a
Compteur b
a@valeur=*(1)
GOTOPRINTDUTEXTE(b@valeur)
```

### berger

Dans une déclaration de troupeau, indique qu'un constructeur doit être appelé lors de l'instanciation. Son corps peut être défini en ligne avec `berger:ASV`; il se termine par `APLUS`. Voir [Berger](../../grammaire/troupeaux/berger.md).

```gotopp
troupeau Compteur
    entier valeur
    berger:ASV
        valeur=*(5)
    APLUS
fintroupeau
Compteur compteur
GOTOPRINTDUTEXTE(compteur@valeur)
```

### machineapingouins

Déclare une méthode appartenant à un troupeau. La méthode `machineapingouin` peut être définie directement dans le troupeau avec `machineapingouin:ASV(paramètres)`; son corps se termine par `APLUS`. Voir [Machines à pingouins](../../grammaire/troupeaux/machines-a-pingouins.md).

```gotopp
troupeau Salut
    pingouin message
    machineapingouin:ASV(nouveauMessage)
        message = &nouveauMessage
    APLUS
fintroupeau
Salut salut
salut@machineapingouin(«Bonjour»)
GOTOPRINTDUTEXTE(&salut@message)
```

### zap et sauvage

Ces modificateurs, placés après un type de troupeau lors d'une déclaration d'instance, demandent une instance non initialisée par le constructeur `berger`. `sauvage` est une forme historique équivalente à `zap`.

```gotopp
troupeau Donnees
    pingouin valeur
    berger
fintroupeau
Donnees zap vide
Donnees sauvage autreVide
```
