# Manipulation de la pile

### dup

Duplique la dernière valeur de la pile.

Quand vous voulez utiliser deux fois le même paramètre, plutôt que le taper deux fois vous pouvez utiliser dup, ce qui est particulièrement utile si ce paramètre est complexe (indice de tableau...).

```gotopp
J<*(3)>=*(5)
x=J<*(3)> MULTIPLICATION dup
GOTOPRINT() GOTO Affiche 25
J<*(3)>= dup # + *(3)
GOTOPRINT() GOTO Affiche 8
```

### suppr

Supprime le dernier élément de la pile.

Ce mot-clef a la particularité de prendre un paramètre et de ne rien faire avec. Autrement dit c'est du gâchi complet de temps processeur. La qualité d'un code GOTO++ se mesurant en nombre d'instructions nécessaires pour faire une tâche, plus il y a de suppr, plus le code est de qualité.

```gotopp
x=*(1028) suppr *(18) suppr *(15)
GOTOPRINT() GOTO Affiche 15.
```
