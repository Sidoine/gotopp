# Divers mots-clefs

### bush

Déclare une constante entière évaluée à la compilation. `deubeulyou` est un alias de `bush`. Voir [les constantes bush](../../grammaire/trucs-avances/constantes-bush.md) pour les expressions et un exemple.

```gotopp
bush reponse = *(1) + *(2)
GOTOPRINTDUTEXTE(&reponse)
```

### BLOC et FINBLOC

Délimitent un bloc lexical sans condition ni boucle. Les variables explicitement déclarées dans le bloc sont locales à celui-ci et peuvent masquer une variable extérieure du même nom. Après `FINBLOC`, le nom extérieur redevient visible; une variable déclarée uniquement dans le bloc n'est plus accessible. Une affectation sans déclaration conserve les règles habituelles des variables implicites.

```gotopp
valeur = *(1)
BLOC
    entier valeur
    valeur = *(2)
    GOTOPRINTDUTEXTE(&valeur)
FINBLOC
GOTOPRINTDUTEXTE(&valeur)
```

### GOTOFINTACHE

Termine la tâche parallèle qui l'exécute. Il est notamment utile dans une tâche lancée avec `GOTOUNIVERSPARALLELEouizzz`.

```gotopp
GOTOUNIVERSPARALLELEouizzz %travail
GOTOFIN
§travail
    GOTOPRINTDUTEXTE(«Tâche terminée»)
    GOTOFINTACHE
```

### existe

Certaines fonctions renvoie une valeur invalide en cas d'erreur. De même, les éléments non initialisés d'un tableau ou d'une table de hachage ont une valeur invalide. Ce mot-clef sert à vérifier la valaditié d'une valeur.

```gotopp
tableau=tab(*(7))
GOTOPRINTDUTEXTE(existe &tableau<*(0)>)
GOTOPRINTDUTEXTE(existe &tableau<*(1)>)
```

### NPARAMS

Renvoie le nombre de paramètres d'une fonction.

Vous pouvez utiliser ce mot-clef si vous voulez exploiter un nombre variable de paramètres dans votre fonction.

```gotopp
%bidule(*(123) *(234) *(346))
GOTOFIN

§bidule:ASV(x)
	pingouin y
	pingouin i
	i=NPARAMS
	y=x
	§Debut
	GOTOGOTO() %%Fin }}*(1)-&i{ MULTIPLICATION ?100{
		!10 GOTOPRINTDUTEXTE(;&y#)
		y=&y++*(1)
		i=-*(1)
	GOTOGOTO() %%Debut
	§Fin
APLUS
```

### GOTOMODULE

Charge un module.

```gotopp
GOTOMODULE chaussettes
```

### GOTOBIBLIOTHEQUE

Charge un autre code source (dont le nom suit).

L'extension .gpp ou .gpt est rajoutée au nom. Le fichier source est rajouté à l'endroit exact où se trouve le GOTOBIBLIOTHEQUE, tel quel. C'est à dire que si ce code source contient des commandes, elles seront exécutées à l'endroit où le GOTOBIBLIOTHEQUE a été inséré.

Remarquez que cette instruction est ignorée si ce fichier a déjà été chargé par un GOTOBIBLIOTHEQUE précédent.

```gotopp
GOTOBIBLIOTHEQUE affichage
```

### estrefvalide

Permet de savoir si une référence est valide.

Quand on se déplace dans un tableau ou une table de hachage avec une référence, il peut être nécessaire de savoir si la référence est valide.

```gotopp
entier valeurs<>
GOTOPRINTDUTEXTE(estrefvalide &valeurs<*(0)>)
```

### BEBEPINGOUIN

Ce mot-clef sert surtout à rendre ce langage plus attractif auprès du jeune public féminin. Si c'est efficace, les mots-clefs PONEY, CHATON et POUPEE seront rajoutés.

Accessoirement, il engendre une nouvelle variable (ou autrement dit un bébé pingouin).

```gotopp
a=BEBEPINGOUIN
&a=*(3)
GOTOPRINTDUTEXTE() &a# GOTO Affiche 3
```

### pastrespermissif

Interdit la déclaration implicite des variables.

Par défaut, le simple fait de mentionner une variable la définit. Si on utilise le mot-clef, cette déclaration est interdite, il faut déclarer explicitement les variables comme dans l'exemple ci-dessous.

```gotopp
pastrespermissif
i=*(5) GOTO Ceci provoque une erreur, i n'est pas déclarée
entier j
j=*(5) GOTO Là c'est bon, j a été déclarée
```

### tailleenlongueur

Renvoie la taille d'une variable. Faites précéder ce mot-clef d'une référence.

Ce mot-clef permet de connaître la taille d'un tableau ou d'une table de hachage en nombre d'éléments ou d'une chaîne de caractères en nombre de caractères.

```gotopp
texte=«pingouin»
GOTOPRINTDUTEXTE(tailleenlongueur &texte)
```

### monpitipingouin

Renvoie la valeur du troupeau sur lequel une machine à pingouin est appliquée, à partir de cette machine à pingouin (pour donner une idée, dans certains langages concurrents, ça s'appelle this).

```gotopp
troupeau Essai
	pingouin a
	machineapingouins b
fintroupeau

Essai essai
essai@a=*(10)
essai@b()
GOTOFIN

b:ASV:Essai
	Essai local
	local==monpitipingouin
	GOTOPRINTDUTEXTE(;) local@a
	GOTO Affiche 10
APLUS
```

### niveaugourou

Indique votre niveau de gourou : faites-le suivre d'un chiffre (0 ou plus), le défaut étant 2. Plus votre niveau est élevé, moins vous avez le droit à des mots-clefs.

```gotopp
niveaugourou 0
GOTOPRINTDUTEXTE(«niveau zéro»)
```

### ` (numéro de troupeau)

Récupère le numéro d'un type de troupeau.

A chaque type de troupeau (excepté les troupeaux prédéfinis, comme par exemple TuerOgre ou Chaussette) est associé un numéro unique qu'il est possible de récupérer pour vérifier le type d'un troupeau.

```gotopp
troupeau Test
fintroupeau
GOTOPRINTDUTEXTE(Test` eg Test`)
```

### GOTOZAP et PAZ

`GOTOZAP Type variable` ouvre un bloc exécuté si `variable` satisfait le test de type; `PAZ` le ferme. Avec `Type!`, le test porte sur le type CLR réel. Sans `!`, le test vérifie la forme structurelle du troupeau. Dans le bloc, la variable est considérée comme ayant le type indiqué. Voir [Vérifier le type d'un pingouin](../../grammaire/troupeaux/machines-a-pingouins.md).

```gotopp
troupeau Personne
    pingouin nom
fintroupeau
Personne candidat
GOTOZAP Personne candidat
    GOTOPRINTDUTEXTE(candidat@nom)
PAZ
```
