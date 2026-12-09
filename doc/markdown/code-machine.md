# Instructions du code machine

## `STOP`

Met fin à l'exécution du programme ou de la tâche.

## `DEFINIR`

**Pile :** `valeur1,reference1`

Assigne valeur1 à reference1.

## `AJOUTER`

**Pile :** `nombre1,nombre2`

Mets dans la pile la somme de nombre1 et nombre2.

## `EXEC`

**Pile :** `fonction1,fonctionmodule1 ou etiquette1`

Exécute la fonction1, fonctionmodule1 ou etiquette1.

## `CONSTANTE`

Ajoute dans la pile la valeur inconnu2 dont le type est type1.

## `VARGLOBREF`

Renvoie une référence sur la variable globale globale1.

## `VARGLOBVAL`

Renvoie la valeur de la variable globale globale1.

## `DEBUTLIGNE`

Vide la pile et indique qu'on est à la ligne entier1.

## `CHANCES`

Empile le nombre flottant chances1.

## `SOUSTRAIRE`

**Pile :** `nombre1,nombre2`

Soustrait nombre1 à nombre2 et empile le résultat.

## `CONVTYPE`

**Pile :** `valeur1`

Change le type de valeur1 en type1.

## `FOIS`

**Pile :** `nombre1,nombre2`

Fait le produit de nombre1 et nombre2 et empile le résultat.

## `SUR`

**Pile :** `nombre1,nombre2`

Divise nombre2 par nombre1 et empile le résultat.

## `VALEUR`

**Pile :** `reference1`

Empile la valeur référencée par reference1.

## `ABSOLUE`

**Pile :** `nombre1`

Empile la valeur absolue de nombre1.

## `OPPOSE`

**Pile :** `nombre1`

Empile l'opposé de nombre1.

## `REGOTO`

**Pile :** `[valeur1]`

Retourne d'une fonction en renvoyant valeur1, si présente.

## `CONCAT`

**Pile :** `chaine1,chaine2`

Concatène chaine1 (à gauche) et chaine2 (à droite) et empile le résultat.

## `TABLEAUREF`

**Pile :** `entier1,reference1`

Renvoie une référence sur un élément d'indice entier1 dans un tableau référencé par reference1.

## `TABLEAUVAL`

**Pile :** `entier1,reference1`

Renvoie la valeur d'un élément d'indice entier1 dans un tableau référencé par reference1.

## `CTABLEAUREF`

**Pile :** `reference1`

Renvoie une référence sur un élément d'indice entier1 d'un tableau référencé par reference1.

## `CTABLEAUVAL`

**Pile :** `reference1`

Renvoie la valeur d'un élément d'indice entier1 d'un tableau référencé par reference1.

## `DEBUTPARAM`

Empile une valeur de type DebutParam, indiquant le début des paramètres d'une fonction.

## `DUPLIQUER`

**Pile :** `valeur1`

Empile deux fois valeur1.

## `SUPPRIMER`

**Pile :** `valeur1`

Ne fait que dépiler valeur1 et n'en fait rien.

## `VARLOCREF`

Renvoie une référence sur la variable locale dont le numéro est passé en opérande.

## `VARLOCREF`

Renvoie la valeur d'une variable locale dont le numéro est passé en opérande.

## `ETIQUETTE`

Empile une étiquette.

## `GOTO`

Se rend à l'étiquette entier1.

## `GOTONONZERO`

**Pile :** `entier2`

Se rend à l'étiquette entier1 si la valeur entier2 est non nulle.

## `HACHAGEREF`

**Pile :** `chaine1,reference1`

Renvoie une référence sur l'élément dont la clef est chaine1, dans un hachage référencé par reference1.

## `HACHAGEVAL`

**Pile :** `chaine1,reference1`

Renvoie la valeur de l'élément dont la clef est chaine1, dans un hachage référencé par reference1.

## `SUPERPLUS`

**Pile :** `valeur1,valeur2`

Un PLUS qui fonctionne sur tous les types de données.

## `INCREMENTER`

**Pile :** `nombre1,reference1`

Augmente de nombre1 la valeur de la variable référencée par reference1.

## `DECREMENTER`

**Pile :** `nombre1,reference1`

Diminue de nombre1 la valeur de la variable référencée par reference1.

## `DIVISEREGAL`

**Pile :** `nombre1,reference1`

Divise par nombre1 la valeur de la variable référencée par reference1.

## `MULTIPLIEREGAL`

**Pile :** `nombre1,reference1`

Multiplie par nombre1 la valeur de la variable référencée par reference1.

## `TAILLE`

**Pile :** `reference1`

Renvoie la taille de l'élément référencé par reference1.

## `VALEURCLEF`

**Pile :** `reference1`

Renvoie le nom de la clef associée à la valeur référencée par reference1 (ce doit être un élément d'une table de hachage).

## `THISREF`

Renvoie une référence sur la propriété entier1 de la classe actuelle.

## `THISVAL`

Renvoie la valeur de la propriété entier1 de la classe actuelle.

## `EXECTHIS`

**Pile :** `fonction ou étiquette, référence sur un troupeau`

Execute la fonction en assignant à this la référence.

## `PROBASAUTERLIGNE`

chances1 sont les chances sur 100 d'aller en entier2.

## `NOUVEAU`

Empile la référence sur une nouvelle variable.

## `INSTANCEDE`

**Pile :** `valeur1, référence2`

La variable référencée par référence2 sera une instance de valeur1.

## `GOTOTACHE`

Crée une nouvelle tâche qui commence en entier1.

## `FINTACHE`

Met fin à la tâche en cours.

## `EGAL`

**Pile :** `nombre1,nombre2`

Empile 1 si nombre1 et nombre2 sont égaux, 0 sinon.

## `INFERIEUR`

**Pile :** `nombre1,nombre2`

Empile 1 si nombre2 est inférieur à nombre1, 0 sinon.

## `SUPERIEUR`

**Pile :** `nombre1,nombre2`

Empile 1 si nombre2 est supérieur à nombre1, 0 sinon.

## `INFEGAL`

**Pile :** `nombre1,nombre2`

Empile 1 si nombre2 est inférieur ou égal à nombre1, 0 sinon.

## `SUPEGAL`

**Pile :** `nombre1,nombre2`

Empile 1 si nombre2 est supérieur ou égal à nombre1, 0 sinon.

## `GOTOZERO`

**Pile :** `entier2`

Se rend en entier1 si entier2 est nul.

## `DEFCONSTR`

Initialise un troupeau de classe classe1 et de dimension entier2.

## `THIS`

Empile une référence sur le troupeau this.

## `EXECTHISC`

**Pile :** `reference1`

Execute la fonction intégrée de numéro entier1 en utilisant comme this l'objet référencé par reference1.

## `EXECTHISMODULE`

**Pile :** `reference1`

Execute la fonction de module de numéro entier1 en utilisant comme this l'objet référencé par reference1.

## `NONOPPOSE`

**Pile :** `nombre1`

Renvoie nombre1, en s'assurant que c'est un nombre si ce n'est pas le cas.

## `ENERREUR`

Définie le numéro de l'instruction où se rendre en cas d'erreur.

## `ERREUR`

Non implémenté. Utiliser la fonction correspondante.

## `OU`

**Pile :** `entier2`

Si entier2 est non nul, se rend à l'instruction entier1 et empile 1.

## `ET`

**Pile :** `entier2`

Si entier2 est nul, se rend à l'instruction entier2 et empiler 0.

## `FINOUET`

**Pile :** `entier2`

Empile 1 si entier2 est non-nul, 0 sinon.

## `ENTIER`

Empile entier1.

## `TYPEDE`

**Pile :** `reference1`

Empile le numéro de classe de la variable référencée par reference1.

## `SWITCH`

**Pile :** `entier2`

Recherche entier2 dans le tableau d'étiquettes indicé par entier1. Si il est trouvé, se rend à l'étiquette dite. Sinon, se rend à l'instruction de continuation associé à ce tableau d'étiquettes.

## `PARAMREF`

Empile une référence sur le paramètre numéro entier1.

## `PARAMVAL`

Empile la valeur du paramètre numéro entier1.

## `ESTREFVALIDE`

**Pile :** `valeur1`

Si le type de valeur1 est «inconnu» empile 0 et 1 sinon.

## `EMPILER2`

**Pile :** `valeur1`

Empile valeur1 dans la pile secondaire.

## `EMPILERTOUT2`

Transfère le contenu de la pile vers la pile secondaire.

## `DEPILER2`

Empile une valeur prise dans la pile secondaire.

## `DEPILERTOUT2`

Transfère le contenu de la pile secondaire vers la pile.

## `VALEUR2`

Copie une valeur prise en haut de la pile secondaire vers la pile.

## `VALEURTOUT2`

Copie toutes les valeurs prises dans la pile secondaire vers la pile.

## `DECALG`

**Pile :** `entier1,entier2`

Décale entier2 de entier1 bits vers la gauche et empile le résultat.

## `DECALD`

**Pile :** `entier1,entier2`

Décale entier2 de entier1 bits vers la droite et empile le résultat.

## `MODULO`

**Pile :** `entier1,entier2`

Empile le reste de la division de entier2 par entier1.

## `ETBIN`

**Pile :** `entier1,entier2`

Empile le résultat d'un et binaire entre entier1 et entier2.

## `OUBIN`

**Pile :** `entier1,entier2`

Empile le résultat d'un ou binaire entre entier1 et entier2.

## `EXISTE`

**Pile :** `reference1`

Empile 1 si reference1 est une référence valide, 0 sinon.
