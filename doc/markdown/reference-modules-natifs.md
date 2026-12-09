# Référence des fonctions et modules natifs

Référence générée depuis les blocs `/*AIDE ... */` du code actuellement supporté.

## `ENTRETONTEXTE`

Lit une ligne de texte sur l'entrée standard.

**Retour :** chaine Ligne lue, ou chaîne vide en fin d'entrée.

## `ENTRETONTEXTEFURTIF`

Lit une ligne de texte sur l'entrée standard.

**Retour :** chaine Ligne lue, ou chaîne vide en fin d'entrée.

## `BEGUEBEGUE`

Répète une chaîne le nombre de fois demandé.

- **chaine** (`chaine`) : Texte à répéter.
- **repetitions** (`entier`) : Nombre de répétitions.

**Retour :** chaine Texte répété.

## `tab`

Crée un tableau contenant tous les paramètres de l'appel.

- **element** (`pingouin`) : Élément du tableau.

**Retour :** tableau Tableau créé.

## `BOITEAPINGOUINS`

Alias historique de tab, crée un tableau à partir des paramètres.

- **element** (`pingouin`) : Élément du tableau.

**Retour :** tableau Tableau créé.

## `PremierPingouin`

Renvoie une référence vers le premier élément d'un tableau ou hachage.

- **table** (`reference`) : Référence sur le conteneur.

**Retour :** reference Référence sur le premier élément, invalide si vide.

## `GOTOPRINT`

Affiche la dernière valeur affectée et termine par un retour à la ligne.

**Retour :** pingouin Dernière valeur affectée.

## `GOTOPRINTDUTEXTE`

Affiche ses paramètres sans retour à la ligne, dans l'ordre de consommation de la pile.

- **texte** (`pingouin`) : Valeur à afficher.

## `BigCrunch`

Attend la fin d'une tâche parallèle.

- **univers** (`universparallele`) : Tâche renvoyée par GOTOUNIVERSPARALLELEouizzz.

## `GOTOCHEPA`

Effectue un saut probabiliste sans adresse de retour.

- **cible** (`etiquette`) : Étiquette de destination.

## `GOTOGOTO`

Effectue un saut probabiliste avec adresse de retour exploitable par REGOTO.

- **cible** (`etiquette`) : Étiquette de destination.

## `INITIALISATION`

Initialise toutes les références reçues avec une valeur aléatoire entre 0 et 100.

- **reference** (`reference`) : Variable à initialiser.

## `OUQUILESTLETEXTE`

Recherche une chaîne ou expression régulière et renvoie la position à partir de 1, ou 0.

- **ou** (`chaine`) : Texte où chercher.
- **quoi** (`pingouin`) : Chaîne ou expression régulière recherchée.

**Retour :** entier Position trouvée, ou 0.

## `bananasplit`

Sépare un texte en tableau à partir d'une chaîne ou expression régulière.

- **chaine** (`chaine`) : Texte source.
- **separateur** (`pingouin`) : Séparateur.

**Retour :** tableau Morceaux obtenus.

## `MonNom`

Renvoie le nom d'hôte de la machine.

**Retour :** chaine Nom d'hôte.

**Module :** `chaussettes`

## `ResoudreIPvQ`

Résout un nom d'hôte en adresse IPv4 encodée en entier.

- **nom** (`chaine`) : Nom d'hôte.

**Retour :** entier Adresse IPv4.

**Module :** `chaussettes`

## `Chomp`

Supprime tous les retours à la ligne à la fin d'une chaîne.

- **chaine** (`chaine`) : Texte à nettoyer.

**Retour :** chaine Chaîne sans retours à la ligne terminaux.

## `chomp`

Alias historique de Chomp, supprime les retours à la ligne à la fin d'une chaîne.

- **chaine** (`chaine`) : Texte à nettoyer.

**Retour :** chaine Chaîne sans retours à la ligne terminaux.

## `NombreDeLettres`

Renvoie la longueur d'une chaîne.

- **chaine** (`chaine`) : Chaîne à mesurer.

**Retour :** entier Nombre de caractères.

## `LeCaracNumero`

Renvoie le caractère à la position indiquée, à partir de 1.

- **chaine** (`chaine`) : Chaîne source.
- **numero** (`entier`) : Position recherchée.

**Retour :** carac Caractère ou espace si la position est invalide.

## `PrendsUnMorceau`

Extrait une portion de chaîne entre deux positions, la fin étant exclue.

- **chaine** (`chaine`) : Chaîne source.
- **depart** (`entier`) : Première position, à partir de 1.
- **fin** (`entier`) : Première position exclue; 0 indique la fin.

**Retour :** chaine Portion extraite.

## `ORDRALPHABETIX`

Compare deux chaînes selon l'ordre ordinal Unicode.

- **a** (`chaine`) : Première chaîne.
- **b** (`chaine`) : Seconde chaîne.

**Retour :** entier -1, 0 ou 1.

## `Marijuana`

Joint les éléments d'un tableau en les séparant par une chaîne.

- **tableau** (`tableau`) : Tableau source.
- **separateur** (`chaine`) : Séparateur.

**Retour :** chaine Chaîne assemblée.

## `Rxmplacxr`

Remplace le premier motif, ou toutes ses occurrences si l'expression porte le modificateur g.

- **source** (`chaine`) : Texte source.
- **motif** (`TuerOgre`) : Expression régulière ou motif texte.
- **substitut** (`chaine`) : Texte de remplacement.

**Retour :** chaine Texte après remplacement.

## `Pousse`

Ajoute un élément à la fin d'un tableau.

- **tableau** (`reference`) : Référence sur le tableau.
- **element** (`pingouin`) : Élément ajouté.

## `Plop`

Retire et renvoie le dernier élément d'un tableau.

- **tableau** (`reference`) : Référence sur le tableau.

**Retour :** pingouin Élément retiré, ou valeur indéfinie si vide.

## `MetsDessous`

Ajoute un élément au début d'un tableau.

- **tableau** (`reference`) : Référence sur le tableau.
- **element** (`pingouin`) : Élément ajouté.

## `EnleveDessous`

Retire et renvoie le premier élément d'un tableau.

- **tableau** (`reference`) : Référence sur le tableau.

**Retour :** pingouin Élément retiré, ou valeur indéfinie si vide.

## `EnleveMilieu`

Retire et renvoie un élément d'un tableau à l'indice donné.

- **tableau** (`reference`) : Référence sur le tableau.
- **indice** (`entier`) : Indice à partir de 0.

**Retour :** pingouin Élément retiré, ou valeur indéfinie si hors limites.

## `Carotte`

Renvoie la racine carrée d'un nombre.

- **a** (`chances`) : Nombre d'entrée.

**Retour :** chances Racine carrée.

## `CentMegaWatts`

Élève un nombre à la puissance d'un autre.

- **a** (`chances`) : Base.
- **b** (`chances`) : Exposant.

**Retour :** chances Puissance calculée.

## `tOUTeNpLUS`

Renvoie la valeur absolue d'un nombre.

- **nombre** (`pingouin`) : Nombre à traiter.

**Retour :** pingouin Valeur absolue.

## `DODO`

Suspend l'exécution pendant un nombre de millisecondes.

- **attente** (`entier`) : Durée d'attente.

## `ENTREUNNOMBRE`

Lit un entier sur l'entrée standard; un texte invalide renvoie zéro.

**Retour :** entier Nombre lu.

## `MontrerCurseur`

Affiche ou cache le curseur texte (sans effet si la sortie n'est pas un terminal).

- **afficher** (`entier`) : 0 pour cacher le curseur, 1 pour le montrer.

## `TapeUneTouche`

Attend une touche et renvoie sa valeur; les flèches ont des valeurs négatives dédiées.

**Retour :** touche Code de la touche.

## `gotoXY`

Déplace le curseur texte (sans effet si la sortie n'est pas un terminal).

- **x** (`entier`) : Coordonnée horizontale.
- **y** (`entier`) : Coordonnée verticale.

## `CouleurTexte`

Change la couleur du texte et du fond quand la console le permet.

- **texte** (`entier`) : Couleur du texte de 0 à 15.
- **fond** (`entier`) : Couleur du fond de 0 à 15, facultatif.

## `NettoyerEcran`

Efface l'écran si la sortie est une console interactive.

## `InfosConsole`

Écrit la largeur et la hauteur de la console dans un tableau.

- **informations** (`reference`) : Tableau recevant largeur puis hauteur.

## `ProtegeonsLaNature`

Renvoie la valeur d'une variable d'environnement.

- **variable** (`chaine`) : Nom de la variable.

**Retour :** chaine Valeur, ou chaîne vide si absente.

## `RepCourant`

Renvoie le chemin relatif du répertoire courant.

**Retour :** chaine «.».

## `RepParent`

Renvoie le chemin du répertoire parent.

**Retour :** chaine «..».

## `ConcatRep`

Assemble un chemin et un nom de sous-répertoire ou fichier.

- **rep** (`chaine`) : Chemin parent.
- **fils** (`chaine`) : Élément enfant.

**Retour :** chaine Chemin assemblé.

## `Quelleheureestil`

Renvoie la date actuelle au format UNIX.

**Retour :** entier64 Secondes écoulées depuis le 1er janvier 1970 UTC.

## `TexteDate`

Formate une date UNIX en texte lisible en UTC.

- **date** (`entier64`) : Secondes depuis le 1er janvier 1970.

**Retour :** chaine Date formatée.

## `DateFichierEnDate`

Convertit une date de fichier au format UNIX. Cette conversion est sans effet sur .NET.

- **datefichier** (`entier64`) : Date de fichier.

**Retour :** entier64 Date UNIX.

## `DateIncomprehensible`

Convertit des composantes de date locale en secondes UNIX.

- **annee** (`entier`) : Année complète.
- **mois** (`entier`) : Mois à partir de 0.
- **jour** (`entier`) : Jour du mois.
- **heures** (`entier`) : Heure.
- **minutes** (`entier`) : Minutes.
- **secondes** (`entier`) : Secondes.

**Retour :** entier64 Date UNIX.

## `ETTelephone`

Renvoie le répertoire de données utilisateur de GOTO++ et crée le sous-répertoire demandé.

- **nom** (`chaine`) : Nom du sous-répertoire.

**Retour :** chaine Chemin créé.

## `GOTODOS`

Exécute une commande système et renvoie son code de sortie.

- **commande** (`chaine`) : Commande à lancer.

**Retour :** entier Code de sortie.

## `boum`

Provoque volontairement une erreur d'exécution.

## `nombreCHEPA`

Renvoie le nombre d'appels de fonctions actuellement imbriqués.

**Retour :** entier Nombre de cadres d'appel.

## `Markov`

Remplace la première occurrence d'un motif à caractères variables et saute à l'étiquette fournie.

- **cible** (`etiquette`) : Étiquette de destination.
- **entree** (`reference`) : Chaîne à modifier.
- **borneinf** (`carac`) : Borne inférieure des caractères variables.
- **bornesup** (`carac`) : Borne supérieure des caractères variables.
- **motif** (`chaine`) : Motif.
- **remplacerpar** (`chaine`) : Texte de remplacement.

## `GOTODANSTEXTE`

Compile et exécute une chaîne contenant du code GOTO++.

- **code** (`chaine`) : Programme à compiler et exécuter.

## `GOTOerreur`

Lève une erreur GOTO++ et la transmet au gestionnaire encasderreurGOTO le plus proche.

- **erreur** (`chaine`) : Message d'erreur facultatif.

## `ChoisisUnEntier`

Choisit un indice d'après les poids des éléments d'un tableau.

- **poids** (`tableau`) : Tableau de poids positifs.

**Retour :** entier Indice choisi.

## `TuerOgre%berger`

Compile une chaîne en expression régulière.

- **chaine** (`chaine`) : Motif à compiler.

## `TuerOgre%Valeur`

Renvoie une capture de la dernière expression régulière ayant correspondu.

- **numero** (`entier`) : Numéro de capture.

**Retour :** chaine Texte capturé.

## `TuerOgre%DerValeur`

Alias de Valeur pour lire une capture de l'expression régulière précédente.

- **numero** (`entier`) : Numéro de capture.

**Retour :** chaine Texte capturé.

## `fichier%OUVRIR`

Ouvre un fichier en lecture ou écriture.

- **nom** (`chaine`) : Chemin du fichier.
- **acces** (`entier`) : 0 pour lire, non nul pour écrire.
- **binaire** (`entier`) : 1 pour le mode binaire.

## `fichier%Fin`

Indique si la fin du fichier a été atteinte.

**Retour :** entier 1 à la fin du fichier, sinon 0.

## `fichier%ChangeMode`

Modifie le mode texte ou binaire du fichier.

- **mode** (`entier`) : 1 pour binaire, 0 pour texte.

## `fichier%TailleFichier`

Renvoie la taille du fichier ouvert en octets.

**Retour :** entier Taille, ou 0 si aucun flux fichier n'est ouvert.

## `Repertoire%ChercherPremier`

Ouvre un répertoire et se place sur son premier élément, en excluant . et .. .

- **repertoire** (`chaine`) : Répertoire à parcourir.

## `Repertoire%ChercherSuivant`

Passe à l'entrée suivante du répertoire.

## `Repertoire%LireNom`

Renvoie le nom de l'entrée courante.

**Retour :** chaine Nom du fichier ou répertoire.

## `Repertoire%LireEstRepertoire`

Indique si l'entrée courante est un répertoire.

**Retour :** entier 1 si répertoire, sinon 0.

## `Repertoire%LireDateModif`

Renvoie la date de modification de l'entrée au format UNIX.

**Retour :** entier64 Secondes UNIX.

## `Repertoire%LireTaille`

Renvoie la taille de l'entrée courante en octets.

**Retour :** entier Taille, zéro pour un répertoire.

## `Repertoire%Fini`

Indique si le parcours du répertoire est terminé.

**Retour :** entier 1 si terminé, sinon 0.

## `Chaussure%Cordonnier`

Crée un serveur TCP sur le port indiqué.

- **port** (`entier`) : Port d'écoute.

**Module :** `chaussettes`

## `Chaussure%Chausser`

Accepte une connexion entrante et renvoie la chaussette correspondante.

**Retour :** Chaussette Instance connectée.

**Module :** `chaussettes`

## `Chaussette%Tricoter`

Se connecte à un serveur TCP.

- **nom** (`chaine`) : Nom d'hôte.
- **port** (`entier`) : Port distant.

**Module :** `chaussettes`

## `Chaussette%Remplir`

Envoie du texte sur la connexion TCP.

- **texte** (`chaine`) : Données envoyées.

**Module :** `chaussettes`

## `Chaussette%Vider`

Lit des données de la connexion TCP.

**Retour :** chaine Données reçues.

**Module :** `chaussettes`

## `Chaussette%LireLigne`

Lit une ligne sur la connexion TCP.

**Retour :** chaine Ligne reçue.

**Module :** `chaussettes`

## `Chaussette%Fermer`

Ferme la connexion TCP.

**Module :** `chaussettes`
