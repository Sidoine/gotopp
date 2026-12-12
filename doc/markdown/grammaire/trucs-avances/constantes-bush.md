# Constantes bush

`bush` déclare une constante dont l'expression entière est évaluée à la compilation. `deubeulyou` est un alias de `bush`.

Les opérations `+`, `-`, `*` et `:` (division entière) sont acceptées entre littéraux entiers :

```gotopp
bush REPONSE = *(40) + *(2)
deubeulyou AUTREREPONSE = *(6) + *(7)
GOTOPRINTDUTEXTE() REPONSE AUTREREPONSE
```

Le compilateur remplace les usages des constantes par leurs valeurs ; une constante ne peut pas être réaffectée. Les expressions contenant une variable, une fonction ou un nombre à virgule ne sont pas des constantes entières calculables.
