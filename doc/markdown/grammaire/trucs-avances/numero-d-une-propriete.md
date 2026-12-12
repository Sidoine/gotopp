# Numéro d'une propriété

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
