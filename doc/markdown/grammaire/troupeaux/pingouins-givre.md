# Pingouins givré

Un pingouin givré est partagé par tous les troupeaux d'un même type. Pour dire qu'un pingouin d'un type de troupeau est givré, il faut rajouter `GIVRE` avant son nom.

```gotopp
troupeau Glop
	pingouin GIVRE Albert
fintroupeau

Glop Blub
Blub@Albert=*(10)
Glob Blob
GOTOPRINTDUTEXTE() ; &Blob@Albert
GOTO Affiche 10
```

Une machine à pingouin peut être givrée elle aussi, auquel cas elle ne peut accéder qu'aux pingouins givrés. Il faut également rajouter le mot-clef `GIVRE` avant son nom.

```gotopp
troupeau Glop
	pingouin GIVRE Albert
	machineapingouins GIVRE Multiplicatrice
fintroupeau

Glop Blub
Blub@Albert=*(10)
Glob Blob
Blob@Multiplicatrice()
GOTO Affiche 10
GOTOFIN

Multiplicatrice:ASV:Glop
	GOTOPRINTDUTEXTE() ; &Albert
APLUS
```

Le berger peut aussi être givré : il est alors appelé à l'endroit où le troupeau est défini.

Vous pouvez rajouter le mot-clef `GIVRE` directement avant le nom du type de troupeau, auquel cas tous les pingouins, toutes les machines à pingouin et l'éventuel berger seront givrés.

Remarque : il est aussi possible d'accéder à un pingouin givré ou à une machine à pingouin givrée en remplaçant le nom du troupeau par le nom du type de troupeau. Ainsi dans l'exemple précédent on aurait pu mettre Glop@Multiplicatrice à la place de Blob@Multiplicatrice.
