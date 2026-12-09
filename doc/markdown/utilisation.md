# Utilisation

## Lancement

L’interpréteur actuel et ses modes de lancement sont décrits dans la page [Interpréteur en ligne de commande](ligne-de-commande.md). Les anciens paramètres de la commande `gpp` ne sont plus pris en charge.

## Code désassemblé

Une petite explication peut s'avérer nécessaire : la machine virtuelle du GOTO++, qui se charge d'exécuter le programme, ne travaille pas directement sur le code source tel que vous l'avez tapé, mais sur un intermédiaire, écrit dans un langage qui lui est particulier. Ce code machine est créé à partir du code source à l'aide du compilateur GOTO++.
