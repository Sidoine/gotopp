# Troupeau anonyme de troupeaux déclarés

Mais là ne s'arrêtent pas là les possibilités incroyables du GOTO++ car il est tout à fait possible de mettre dans une variable un troupeau anonyme de troupeaux déclarés. Ou des troupeaux déclarés dans des troupeaux anonymes de troupeaux anonymes. Ou... Pour cela on utilise <> qu'on rajoute autant de fois que nécessaire après le nom de la variable quand on la déclare :

```gotopp
Machin TroupeauDeTroupeauxDeTroupeaux<><>
TroupeauDeTroupeauxDeTroupeaux<*(1)><*(18)>@Bertrand=*(5)
```

Et bien sûr il est tout à fait possible de mettre ces troupeaux anonymes dans des troupeaux déclarés :

```gotopp
troupeau Complique
	Machin Troupeau<>
	pingouin Charles
fintroupeau

Complique Aie<>
Aie<*(2)>@Troupeau<*(5)>@Bertrand=*(5)
```
