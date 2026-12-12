# Berger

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
