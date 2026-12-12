# Changement de type de troupeau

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
