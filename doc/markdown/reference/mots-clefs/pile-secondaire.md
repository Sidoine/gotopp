# Pile secondaire

À côté de la pile normale des variables, il y a une pile secondaire qui n'est utilisée que par les vrais gourous.

Les symboles qui permettent de la manipuler ont tous une priorité de 1 par rapport aux opérateurs.

| @+ | Prend une valeur dans la pile et la rajoute en haut de la pile secondaire. |
| --- | --- |
| @+* | Transfère toutes les valeurs de la pile primaire vers la pile secondaire. |
| @- | Enlève une valeur du haut de la pile secondaire et la met dans la pile primaire. |
| @-* | Transfère le contenu de la pile secondaire vers la pile primaire. |
| @: | Copie la valeur du haut de la pile secondaire dans la pile primaire. |
| @:* | Copie le contenu de la pile secondaire dans la pile primaire. |
