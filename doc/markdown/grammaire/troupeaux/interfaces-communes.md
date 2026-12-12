# Interfaces communes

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
