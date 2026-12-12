# Syntaxe

Les expressions régulières du GOTO++ sont basées sur le code de Henry Spencer. Quelques possibilités y ont été rajoutées, mais on est loin de pouvoir faire tout ce qu'on peut faire en Perl.

### Classes de caractères

Vous pouvez utiliser des classes de caractères, genre [a-z02-9], qui signifie « un caractère entre a et z ou un 0 ou un caractère entre 2 et 9 ». Vous pouvez aussi utiliser sa négation, en rajoutant au début un ^, genre [^a-z02-9].

### Parenthèses

Vous pouvez mettre des bidules entre parenthèses, et séparer plusieurs choix avec |. Par exemple (abc|def|ghi) signifie « abc ou def ou ghi ». En plus la machine d'expression régulière se rappelera de ce qui correspond au machin entre parenthèses et vous pourrez y faire référence par la suite en utilisant un numéro de 1 à 9.

- soit dans l'expression régulière elle-même avec \1 à \9 ;
- soit en dehors de l'expression régulière avec la machine à pingouin givrée Valeur de TuerOgre, à laquelle il faut passer le numéro des parenthèses en paramètre.

```gotopp
a=^/([a-z][a-z])\1/
GOTO Cette expression régulière repère deux paires identiques de lettres
GOTO qui se suivent genre «bfbf».
OUQUILESTLETEXTE(«azertrty» &a)
GOTOPRINTDUTEXTE(;TuerOgre@Valeur(*(1))) GOTO Affiche rt
```

### Répétitions

Vous pouvez indiquer qu'un motif (un caractère, un truc entre parenthèses ou une classe de caractères) se répète. Si vous mettez +, il se répète une ou plusieurs fois, si vous mettez *, soit il est absent soit il se répète une ou plusieurs fois. Enfin le ? indique que le motif est optionnel.

```gotopp
^/ab?c/ GOTO OK pour machin et abcdef
^/(ab)+/ GOTO OK pour abababab
^/ab*c/ GOTO OK pour machin et zabbbbc
```

### Caractères spéciaux

Ils commencent par \.

- \t est la tabulation ;
- \n est la nouvelle ligne ;
- \r est le retour chariot ;
- \\ est \ ;
- \0 est le caractère nul ;

Il y a aussi les classes de caractères :

- \w est équivalent à [0-9a-z_] ;
- \W est équivalent à [^0-9a-z_] ;
- \s est équivalent à [\n\r\t ] ;
- \S est équivalent à [^\n\r\t ] ;
- \d est équivalent à [0-9] ;
- \D est équivalent à [^0-9].
