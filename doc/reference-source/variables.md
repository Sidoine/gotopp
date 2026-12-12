# Variables prédéfinies

## `parametre`

**Catégorie :** Diverses variables

Troupeau contenant l'ensemble des paramètres passés au programme.  parametre<*(0)> est le premier paramètre.

## `entreestd`

**Catégorie :** Diverses variables

Fichier de l'entrée standard.

## `sortiestd`

**Catégorie :** Diverses variables

Fichier de la sortie standard.

## `erreurstd`

**Catégorie :** Diverses variables

Fichier de la sortie d'erreur standard.

## `TexteErreur`

**Catégorie :** Diverses variables

Contient la valeur passée en paramètre à `GOTOerreur`.

## `TOUCHEBAS`, `TOUCHEHAUT`, `TOUCHEGAUCHE`, `TOUCHEDROITE` et `TOUCHEECHAP`

**Catégorie :** Clavier

Constantes numériques associées aux touches bas, haut, gauche, droite et Échap. Les quatre flèches ont respectivement les valeurs `-80`, `-72`, `-75` et `-77`; Échap vaut `27`. Elles peuvent notamment servir de choix dans un bloc `GOTOMULTIPLE` :

```gotopp
GOTOMULTIPLE &TOUCHEBAS
?&TOUCHEBAS?
    GOTOPRINTDUTEXTE(«flèche bas»)
FINGOTOMULTIPLE
```
