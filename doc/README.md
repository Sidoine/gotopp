# Documentation GOTO++

La version Markdown du manuel est dans [`markdown/README.md`](markdown/README.md). Elle couvre le guide du langage, les opérateurs, les variables prédéfinies, les instructions machine et la référence des fonctions et modules natifs actuellement supportés.

Les textes documentaires historiques restent dans [`src/`](src/), et les sources C++ archivées dans [`legacy/`](../legacy/). La référence native publiée est générée exclusivement depuis les blocs `/*AIDE ... */` de `GotoSharp/`. Pour régénérer les pages Markdown UTF-8 après une modification de la documentation du langage ou des commentaires d’aide C#, exécutez `python doc/convert_to_markdown.py` depuis la racine du dépôt.
