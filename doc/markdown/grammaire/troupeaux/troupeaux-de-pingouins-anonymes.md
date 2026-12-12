# Troupeaux de pingouins anonymes

Un troupeau anonyme peut être créé directement dans une variable en listant ses pingouins. La forme en bloc est :

```gotopp
UnTroupeau = troupeau
  pingouin a
  pingouin b
fintroupeau
```

Pour une déclaration courte, `avec` sépare les pingouins :

```gotopp
UnTroupeau = pingouin a avec pingouin b
```

Dans les deux cas, `UnTroupeau` est un pingouin dynamique dont les propriétés `a` et `b` sont initialisées à zéro.

Toute variable est potentiellement un troupeau de pingouins. Si vous la considérez en tant que tel, alors ce sera un troupeau de pingouins. Pour accéder à un pingouin du troupeau, il suffit de donner son numéro entre < et > (le premier pingouin a le numéro 0). Exemple :

```gotopp
J=*(3) GOTO Là J est un entier
J<*(3)>=*(5) GOTO Maintenant J est un troupeau
GOTO Le quatrième pingouin vaut 5
Z=&J<*(3)>
GOTO Z vaut à présent 5
Z=&J<*(2)+*(1)>
GOTO Là aussi...
```
