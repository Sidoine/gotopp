# Troupeaux de pingouins déclarés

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
