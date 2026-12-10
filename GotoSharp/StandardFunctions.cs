using System.Globalization;
using System.Text.RegularExpressions;

namespace GotoPP;

/// <summary>Portable implementations of legacy global native functions.</summary>
internal static class StandardFunctions
{
    /*AIDE ENTRETONTEXTE
Lit une ligne de texte sur l'entrée standard.
\retour chaine Ligne lue, ou chaîne vide en fin d'entrée.
*/
    /*AIDE ENTRETONTEXTEFURTIF
Lit une ligne de texte sur l'entrée standard.
\retour chaine Ligne lue, ou chaîne vide en fin d'entrée.
*/
    /*AIDE BEGUEBEGUE
Répète une chaîne le nombre de fois demandé.
\param chaine chaine Texte à répéter.
\param repetitions entier Nombre de répétitions.
\retour chaine Texte répété.
*/
    /*AIDE tab
Crée un tableau contenant tous les paramètres de l'appel.
\param element pingouin Élément du tableau.
\etc
\retour tableau Tableau créé.
*/
    /*AIDE BOITEAPINGOUINS
Alias historique de tab, crée un tableau à partir des paramètres.
\param element pingouin Élément du tableau.
\etc
\retour tableau Tableau créé.
*/
    /*AIDE PremierPingouin
Renvoie une référence vers le premier élément d'un tableau ou hachage.
\param table reference Référence sur le conteneur.
\retour reference Référence sur le premier élément, invalide si vide.
*/
    /*AIDE GOTOPRINT
Affiche la dernière valeur affectée et termine par un retour à la ligne.
\retour pingouin Dernière valeur affectée.
*/
    /*AIDE GOTOPRINTDUTEXTE
Affiche ses paramètres sans retour à la ligne, dans l'ordre de consommation de la pile.
\param texte pingouin Valeur à afficher.
\etc
*/
    /*AIDE BigCrunch
Attend la fin d'une tâche parallèle.
\param univers universparallele Tâche renvoyée par GOTOUNIVERSPARALLELEouizzz.
*/
    /*AIDE GOTOCHEPA
Effectue un saut probabiliste sans adresse de retour.
\param cible etiquette Étiquette de destination.
\etc
*/
    /*AIDE GOTOGOTO
Effectue un saut probabiliste avec adresse de retour exploitable par REGOTO.
\param cible etiquette Étiquette de destination.
\etc
*/
    /*AIDE INITIALISATION
Initialise toutes les références reçues avec une valeur aléatoire entre 0 et 100.
\param reference reference Variable à initialiser.
\etc
*/
    /*AIDE OUQUILESTLETEXTE
Recherche une chaîne ou expression régulière et renvoie la position à partir de 1, ou 0.
\param ou chaine Texte où chercher.
\param quoi pingouin Chaîne ou expression régulière recherchée.
\retour entier Position trouvée, ou 0.
*/
    /*AIDE bananasplit
Sépare un texte en tableau à partir d'une chaîne ou expression régulière.
\param chaine chaine Texte source.
\param separateur pingouin Séparateur.
\retour tableau Morceaux obtenus.
*/
    /*AIDE MonNom
Renvoie le nom d'hôte de la machine.
\retour chaine Nom d'hôte.
\module chaussettes
*/
    /*AIDE ResoudreIPvQ
Résout un nom d'hôte en adresse IPv4 encodée en entier.
\param nom chaine Nom d'hôte.
\retour entier Adresse IPv4.
\module chaussettes
*/
    /*AIDE Chomp
Supprime tous les retours à la ligne à la fin d'une chaîne.
\param chaine chaine Texte à nettoyer.
\retour chaine Chaîne sans retours à la ligne terminaux.
*/
    /*AIDE chomp
Alias historique de Chomp, supprime les retours à la ligne à la fin d'une chaîne.
\param chaine chaine Texte à nettoyer.
\retour chaine Chaîne sans retours à la ligne terminaux.
*/
    /*AIDE NombreDeLettres
Renvoie la longueur d'une chaîne.
\param chaine chaine Chaîne à mesurer.
\retour entier Nombre de caractères.
*/
    /*AIDE LeCaracNumero
Renvoie le caractère à la position indiquée, à partir de 1.
\param chaine chaine Chaîne source.
\param numero entier Position recherchée.
\retour carac Caractère ou espace si la position est invalide.
*/
    /*AIDE PrendsUnMorceau
Extrait une portion de chaîne entre deux positions, la fin étant exclue.
\param chaine chaine Chaîne source.
\param depart entier Première position, à partir de 1.
\param fin entier Première position exclue; 0 indique la fin.
\retour chaine Portion extraite.
*/
    /*AIDE ORDRALPHABETIX
Compare deux chaînes selon l'ordre ordinal Unicode.
\param a chaine Première chaîne.
\param b chaine Seconde chaîne.
\retour entier -1, 0 ou 1.
*/
    /*AIDE Marijuana
Joint les éléments d'un tableau en les séparant par une chaîne.
\param tableau tableau Tableau source.
\param separateur chaine Séparateur.
\retour chaine Chaîne assemblée.
*/
    /*AIDE Rxmplacxr
Remplace le premier motif, ou toutes ses occurrences si l'expression porte le modificateur g.
\param source chaine Texte source.
\param motif TuerOgre Expression régulière ou motif texte.
\param substitut chaine Texte de remplacement.
\retour chaine Texte après remplacement.
*/
    /*AIDE Pousse
Ajoute un élément à la fin d'un tableau.
\param tableau reference Référence sur le tableau.
\param element pingouin Élément ajouté.
*/
    /*AIDE Plop
Retire et renvoie le dernier élément d'un tableau.
\param tableau reference Référence sur le tableau.
\retour pingouin Élément retiré, ou valeur indéfinie si vide.
*/
    /*AIDE MetsDessous
Ajoute un élément au début d'un tableau.
\param tableau reference Référence sur le tableau.
\param element pingouin Élément ajouté.
*/
    /*AIDE EnleveDessous
Retire et renvoie le premier élément d'un tableau.
\param tableau reference Référence sur le tableau.
\retour pingouin Élément retiré, ou valeur indéfinie si vide.
*/
    /*AIDE EnleveMilieu
Retire et renvoie un élément d'un tableau à l'indice donné.
\param tableau reference Référence sur le tableau.
\param indice entier Indice à partir de 0.
\retour pingouin Élément retiré, ou valeur indéfinie si hors limites.
*/
    /*AIDE Carotte
Renvoie la racine carrée d'un nombre.
\param a chances Nombre d'entrée.
\retour chances Racine carrée.
*/
    /*AIDE CentMegaWatts
Élève un nombre à la puissance d'un autre.
\param a chances Base.
\param b chances Exposant.
\retour chances Puissance calculée.
*/
    /*AIDE tOUTeNpLUS
Renvoie la valeur absolue d'un nombre.
\param nombre pingouin Nombre à traiter.
\retour pingouin Valeur absolue.
*/
    /*AIDE DODO
Suspend l'exécution pendant un nombre de millisecondes.
\param attente entier Durée d'attente.
*/
    /*AIDE ENTREUNNOMBRE
Lit un entier sur l'entrée standard; un texte invalide renvoie zéro.
\retour entier Nombre lu.
*/
    /*AIDE MontrerCurseur
Affiche ou cache le curseur texte (sans effet si la sortie n'est pas un terminal).
\param afficher entier 0 pour cacher le curseur, 1 pour le montrer.
*/
    /*AIDE TapeUneTouche
Attend une touche et renvoie sa valeur; les flèches ont des valeurs négatives dédiées.
\retour touche Code de la touche.
*/
    /*AIDE gotoXY
Déplace le curseur texte (sans effet si la sortie n'est pas un terminal).
\param x entier Coordonnée horizontale.
\param y entier Coordonnée verticale.
*/
    /*AIDE CouleurTexte
Change la couleur du texte et du fond quand la console le permet.
\param texte entier Couleur du texte de 0 à 15.
\param fond entier Couleur du fond de 0 à 15, facultatif.
*/
    /*AIDE NettoyerEcran
Efface l'écran si la sortie est une console interactive.
*/
    /*AIDE InfosConsole
Écrit la largeur et la hauteur de la console dans un tableau.
\param informations reference Tableau recevant largeur puis hauteur.
*/
    /*AIDE ProtegeonsLaNature
Renvoie la valeur d'une variable d'environnement.
\param variable chaine Nom de la variable.
\retour chaine Valeur, ou chaîne vide si absente.
*/
    /*AIDE RepCourant
Renvoie le chemin relatif du répertoire courant.
\retour chaine «.».
*/
    /*AIDE RepParent
Renvoie le chemin du répertoire parent.
\retour chaine «..».
*/
    /*AIDE ConcatRep
Assemble un chemin et un nom de sous-répertoire ou fichier.
\param rep chaine Chemin parent.
\param fils chaine Élément enfant.
\retour chaine Chemin assemblé.
*/
    /*AIDE Quelleheureestil
Renvoie la date actuelle au format UNIX.
\retour entier64 Secondes écoulées depuis le 1er janvier 1970 UTC.
*/
    /*AIDE TexteDate
Formate une date UNIX en texte lisible en UTC.
\param date entier64 Secondes depuis le 1er janvier 1970.
\retour chaine Date formatée.
*/
    /*AIDE DateFichierEnDate
Convertit une date de fichier au format UNIX. Cette conversion est sans effet sur .NET.
\param datefichier entier64 Date de fichier.
\retour entier64 Date UNIX.
*/
    /*AIDE DateIncomprehensible
Convertit des composantes de date locale en secondes UNIX.
\param annee entier Année complète.
\param mois entier Mois à partir de 0.
\param jour entier Jour du mois.
\param heures entier Heure.
\param minutes entier Minutes.
\param secondes entier Secondes.
\retour entier64 Date UNIX.
*/
    /*AIDE ETTelephone
Renvoie le répertoire de données utilisateur de GOTO++ et crée le sous-répertoire demandé.
\param nom chaine Nom du sous-répertoire.
\retour chaine Chemin créé.
*/
    /*AIDE GOTODOS
Exécute une commande système et renvoie son code de sortie.
\param commande chaine Commande à lancer.
\retour entier Code de sortie.
*/
    /*AIDE boum
Provoque volontairement une erreur d'exécution.
*/
    /*AIDE nombreCHEPA
Renvoie le nombre d'appels de fonctions actuellement imbriqués.
\retour entier Nombre de cadres d'appel.
*/
    /*AIDE Markov
Remplace la première occurrence d'un motif à caractères variables et saute à l'étiquette fournie.
\param cible etiquette Étiquette de destination.
\param entree reference Chaîne à modifier.
\param borneinf carac Borne inférieure des caractères variables.
\param bornesup carac Borne supérieure des caractères variables.
\param motif chaine Motif.
\param remplacerpar chaine Texte de remplacement.
*/
    /*AIDE GOTODANSTEXTE
Compile et exécute une chaîne contenant du code GOTO++.
\param code chaine Programme à compiler et exécuter.
*/
    /*AIDE GOTOerreur
Lève une erreur GOTO++ et la transmet au gestionnaire encasderreurGOTO le plus proche.
\param erreur chaine Message d'erreur facultatif.
*/
    /*AIDE ChoisisUnEntier
Choisit un indice d'après les poids des éléments d'un tableau.
\param poids tableau Tableau de poids positifs.
\retour entier Indice choisi.
*/
    /*AIDE TuerOgre%berger
Compile une chaîne en expression régulière.
\param chaine chaine Motif à compiler.
*/
    /*AIDE TuerOgre%Valeur
Renvoie une capture de la dernière expression régulière ayant correspondu.
\param numero entier Numéro de capture.
\retour chaine Texte capturé.
*/
    /*AIDE TuerOgre%DerValeur
Alias de Valeur pour lire une capture de l'expression régulière précédente.
\param numero entier Numéro de capture.
\retour chaine Texte capturé.
*/
    public static void Register(BuiltinFunctionRegistry registry)
    {
        registry.Register("ENTRETONTEXTE",(context,args)=>{Arity(args,0,"ENTRETONTEXTE");return context.Input.ReadLine()??string.Empty;});
        registry.Register("ENTRETONTEXTEFURTIF",(context,args)=>{Arity(args,0,"ENTRETONTEXTEFURTIF");return OperatingSystem.IsBrowser()||Console.IsInputRedirected?context.Input.ReadLine()??string.Empty:ReadHiddenLine();});
        registry.Register("Chomp",(_,args)=>Chomp(Text(Arg(args,0,"Chomp"))));
        registry.Register("chomp",(_,args)=>Chomp(Text(Arg(args,0,"chomp"))));
        registry.Register("BEGUEBEGUE",(_,args)=>string.Concat(Enumerable.Repeat(Text(Arg(args,1,"BEGUEBEGUE")),Math.Clamp(Int(Arg(args,0,"BEGUEBEGUE")),0,1_000_000))));
        registry.Register("NombreDeLettres",(_,args)=>(double)Text(Arg(args,0,"NombreDeLettres")).Length);
        registry.Register("LeCaracNumero",(_,args)=>new CharacterValue(CharacterAt(Text(Arg(args,1,"LeCaracNumero")),Int(Arg(args,0,"LeCaracNumero")))));
        registry.Register("PrendsUnMorceau",(_,args)=>Substring(Text(Arg(args,2,"PrendsUnMorceau")),Int(Arg(args,1,"PrendsUnMorceau")),Int(Arg(args,0,"PrendsUnMorceau"))));
        registry.Register("ORDRALPHABETIX",(_,args)=>(double)Math.Sign(string.CompareOrdinal(Text(Arg(args,1,"ORDRALPHABETIX")),Text(Arg(args,0,"ORDRALPHABETIX")))));
        registry.Register("Marijuana",(_,args)=>Join(Arg(args,1,"Marijuana"),Text(Arg(args,0,"Marijuana"))));
        registry.Register("Rxmplacxr",(_,args)=>Replace(Text(Arg(args,2,"Rxmplacxr")),Arg(args,1,"Rxmplacxr"),Text(Arg(args,0,"Rxmplacxr"))));
        registry.Register("Pousse",(context,args)=>{context.InsertArrayElement(Arg(args,1,"Pousse"),Arg(args,0,"Pousse"),false);return null;});
        registry.Register("Plop",(_,args)=>{var array=ArrayArgument(args,0,"Plop");if(array.Count==0)return null;var item=array[^1];array.RemoveAt(array.Count-1);return item;});
        registry.Register("MetsDessous",(context,args)=>{context.InsertArrayElement(Arg(args,1,"MetsDessous"),Arg(args,0,"MetsDessous"),true);return null;});
        registry.Register("EnleveDessous",(_,args)=>{var array=ArrayArgument(args,0,"EnleveDessous");if(array.Count==0)return null;var item=array[0];array.RemoveAt(0);return item;});
        registry.Register("EnleveMilieu",(_,args)=>{var array=ArrayArgument(args,1,"EnleveMilieu");int index=Int(Arg(args,0,"EnleveMilieu"));if(index<0)throw new Exception("indice négatif");if(index>=array.Count)return null;var item=array[index];array.RemoveAt(index);return item;});
        registry.Register("Carotte",(_,args)=>Math.Sqrt(Number(Arg(args,0,"Carotte"))));
        registry.Register("CentMegaWatts",(_,args)=>Math.Pow(Number(Arg(args,1,"CentMegaWatts")),Number(Arg(args,0,"CentMegaWatts"))));
        registry.Register("tOUTeNpLUS",(_,args)=>Math.Abs(Number(Arg(args,0,"tOUTeNpLUS"))));
        registry.Register("DODO",(_,args)=>{Thread.Sleep(Math.Clamp(Int(Arg(args,0,"DODO")),0,int.MaxValue));return null;});
        registry.Register("INITIALISATION",(_,args)=>{foreach(var item in args){if(item is not ReferenceValue reference)throw new Exception("variable attendue");reference.Write(Random.Shared.NextDouble()*100d);}return null;});
        registry.Register("ProtegeonsLaNature",(_,args)=>Environment.GetEnvironmentVariable(Text(Arg(args,0,"ProtegeonsLaNature")))??string.Empty);
        registry.Register("GOTODANSTEXTE",(context,args)=>{context.ExecuteSource(Text(Arg(args,0,"GOTODANSTEXTE")));return null;});
        registry.Register("RepCourant",(_,args)=>".");
        registry.Register("RepParent",(_,args)=>"..");
        registry.Register("ConcatRep",(_,args)=>Path.Combine(Text(Arg(args,1,"ConcatRep")),Text(Arg(args,0,"ConcatRep"))));
        registry.Register("ETTelephone",(_,args)=>AppDataDirectory(Text(Arg(args,0,"ETTelephone"))));
        registry.Register("Quelleheureestil",(_,args)=>(double)DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        registry.Register("TexteDate",(_,args)=>DateTimeOffset.FromUnixTimeSeconds(Long(Arg(args,0,"TexteDate"))).UtcDateTime.ToString("F",CultureInfo.CurrentCulture));
        registry.Register("DateFichierEnDate",(_,args)=>Number(Arg(args,0,"DateFichierEnDate")));
        registry.Register("DateIncomprehensible",(_,args)=>ToUnixDate(args));
        registry.Register("MontrerCurseur",(context,args)=>{Arity(args,1,"MontrerCurseur");context.SetCursorVisible(Int(args[0])!=0);return null;});
        registry.Register("gotoXY",(_,args)=>{Arity(args,2,"gotoXY");SetCursorPosition(Int(args[1]),Int(args[0]));return null;});
        registry.Register("CouleurDuTexte",(_,args)=>{SetColors(args);return null;});
        registry.Register("NettoyerEcran",(_,args)=>{Arity(args,0,"NettoyerEcran");if(!Console.IsOutputRedirected)try{Console.Clear();}catch(IOException){}catch(PlatformNotSupportedException){}return null;});
        registry.Register("InfosConsole",(_,args)=>{Arity(args,1,"InfosConsole");if(args[0] is not ReferenceValue reference)throw new Exception("passez une référence vers un tableau en paramètre de InfosConsole");var array=Read(reference) as List<object?>??new List<object?>();while(array.Count<2)array.Add(0d);array[0]=(double)(Console.IsOutputRedirected?0:Console.WindowWidth);array[1]=(double)(Console.IsOutputRedirected?0:Console.WindowHeight);reference.Write(array);return null;});
        registry.Register("TapeUneTouche",(context,args)=>{Arity(args,0,"TapeUneTouche");if(!OperatingSystem.IsBrowser()&&!Console.IsInputRedirected){var key=Console.ReadKey(true);return (double)(key.Key switch{ConsoleKey.DownArrow=>-80,ConsoleKey.UpArrow=>-72,ConsoleKey.LeftArrow=>-75,ConsoleKey.RightArrow=>-77,ConsoleKey.Escape=>27,_=>key.KeyChar});}int value=context.Input.Read();return value<0?0d:(double)value;});
        registry.Register("GOTODOS",(_,args)=>RunShell(Text(Arg(args,0,"GOTODOS"))));
        registry.Register("boum",(_,args)=>throw new Exception("boum !"));
        registry.Register("nombreCHEPA",(context,args)=>(double)context.CallDepth);
        registry.Register("Markov",(context,args)=>Markov(context,args));
        registry.Register("ChoisisUnEntier",(_,args)=>ChooseWeighted(Arg(args,0,"ChoisisUnEntier")));
    }

    private static object? Arg(IReadOnlyList<object?> args,int index,string name)=>index>=args.Count?throw new ArgumentException($"{name} received too few arguments"):args[index];
    private static void Arity(IReadOnlyList<object?> args,int count,string name){if(args.Count!=count)throw new ArgumentException($"{name} expects {count} argument(s)");}
    private static object? Read(object? value){while(value is ReferenceValue reference)value=reference.Read();return value is ClrObjectInstance clr?clr.Instance:value;}
    private static string Text(object? value)=>Read(value) switch{CharacterValue character=>character.Value.ToString(),ChanceValue chance=>chance.Value.ToString("F6",CultureInfo.InvariantCulture),null=>string.Empty,var result=>Convert.ToString(result,CultureInfo.InvariantCulture)??string.Empty};
    private static double Number(object? value)=>Read(value) switch{CharacterValue character=>character.Value,ChanceValue chance=>chance.Value,null=>0d,var result=>Convert.ToDouble(result,CultureInfo.InvariantCulture)};
    private static long Long(object? value)=>Convert.ToInt64(Number(value),CultureInfo.InvariantCulture);
    private static int Int(object? value)=>Convert.ToInt32(Number(value),CultureInfo.InvariantCulture);
    internal static int ParseIntegerPrefix(string text)
    {
        int index=0;while(index<text.Length&&char.IsWhiteSpace(text[index]))index++;
        int start=index;if(index<text.Length&&text[index] is '+' or '-')index++;
        int digits=index;while(index<text.Length&&text[index] is >= '0' and <= '9')index++;
        return index==digits||!int.TryParse(text[start..index],NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out int value)?0:value;
    }
    private static char CharacterAt(string text,int position)=>position>0&&position<=text.Length?text[position-1]:' ';
    private static char Char(object? value)=>Read(value) switch{CharacterValue character=>character.Value,string text when text.Length>0=>text[0],_=>Convert.ToChar(Number(value),CultureInfo.InvariantCulture)};
    private static string Substring(string text,int start,int end){if(end<1||end>text.Length+1)end=text.Length+1;if(start<1)start=1;return start>=end?string.Empty:text.Substring(start-1,end-start);}
    private static object? Join(object? value,string separator)=>Read(value) is IEnumerable<object?> items?string.Join(separator,items.Select(Text)):throw new ArgumentException("Marijuana expects a table");
    private static string Chomp(string text){int end=text.Length;while(end>0&&text[end-1] is '\r' or '\n')end--;return text[..end];}
    private static string ReadHiddenLine()
    {
        var result=new System.Text.StringBuilder();
        while(true)
        {
            var key=Console.ReadKey(true);
            if(key.Key is ConsoleKey.Enter)return result.ToString();
            if(key.Key is ConsoleKey.Backspace){if(result.Length>0)result.Length--;continue;}
            if(!char.IsControl(key.KeyChar))result.Append(key.KeyChar);
        }
    }
    private static string Replace(string text,object? pattern,string replacement){var regex=pattern is RegexValue value?value.Compiled:new Regex(Text(pattern));bool global=pattern is RegexValue expression&&expression.Global;return global?regex.Replace(text,replacement):regex.Replace(text,replacement,1);}
    private static object? Markov(BuiltinCallContext context,IReadOnlyList<object?> args)
    {
        if(args.Count!=6)throw new ArgumentException("Markov expects six arguments");
        string replacement=Text(args[0]),pattern=Text(args[1]);char upper=Char(args[2]),lower=Char(args[3]);
        if(args[4] is not ReferenceValue reference)throw new Exception("le deuxième paramètre doit être une référence");
        if(Read(reference) is not string source)throw new Exception("Markov requires a string reference");
        int target=Int(args[5]);
        for(int start=0;start<source.Length;start++)
        {
            var bindings=new Dictionary<char,char>();int cursor=start,part=0;
            for(;part<pattern.Length&&cursor<source.Length;part++,cursor++)
            {
                char marker=pattern[part],value=source[cursor];
                if(marker>=lower&&marker<=upper)
                {
                    if(bindings.TryGetValue(marker,out char previous)){if(value!=previous)break;}
                    else if(value>=lower&&value<=upper)bindings[marker]=value;else break;
                }
                else if(marker!=value)break;
            }
            if(part!=pattern.Length)continue;
            var inserted=new System.Text.StringBuilder(replacement.Length);
            foreach(char character in replacement)
            {
                if(character>=lower&&character<=upper)
                {
                    if(!bindings.TryGetValue(character,out char bound))throw new Exception("un caractère de rappel dans la chaîne de droite n'est pas présent dans la chaîne de gauche");
                    inserted.Append(bound);
                }
                else inserted.Append(character);
            }
            reference.Write(source[..start]+inserted+source[(start+pattern.Length)..]);context.Goto(target);return null;
        }
        return null;
    }
    private static double ChooseWeighted(object? value)
    {
        object? target=Read(value);if(target is not IEnumerable<object?> weights)throw new ArgumentException("ChoisisUnEntier expects an array of weights");
        var values=weights.Select(Number).ToArray();double total=values.Sum();if(values.Length==0)return 0d;
        double point=Random.Shared.NextDouble()*total,cumulative=0;
        for(int i=0;i<values.Length;i++){cumulative+=values[i];if(cumulative>=point)return i;}
        return values.Length-1;
    }
    private static List<object?> ArrayArgument(IReadOnlyList<object?> args,int index,string name)
    {
        if(Arg(args,index,name) is not ReferenceValue reference)throw new Exception("passez une référence");
        var target=Read(reference);
        if(target is List<object?> array)return array;
        if(target is double or null){var created=new List<object?>();reference.Write(created);return created;}
        throw new Exception("array operation requires an array reference");
    }
    private static string AppDataDirectory(string name){string path=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"GOTO++",name);Directory.CreateDirectory(path);return path;}
    private static double ToUnixDate(IReadOnlyList<object?> args)
    {
        int[] values=new int[6];for(int i=0;i<Math.Min(args.Count,6);i++)values[i]=Int(args[args.Count-1-i]);
        var date=new DateTime(values[0],1,1,0,0,0,DateTimeKind.Local).AddMonths(values[1]).AddDays(values[2]-1).AddHours(values[3]).AddMinutes(values[4]).AddSeconds(values[5]);
        return new DateTimeOffset(date).ToUnixTimeSeconds();
    }
    private static void SetCursorPosition(int x,int y){if(Console.IsOutputRedirected)return;try{Console.SetCursorPosition(x,y);}catch(IOException){}catch(ArgumentOutOfRangeException){}catch(PlatformNotSupportedException){}}
    private static void SetColors(IReadOnlyList<object?> args)
    {
        if(args.Count is <1 or >2)throw new ArgumentException("CouleurDuTexte expects one or two arguments");if(Console.IsOutputRedirected)return;
        int foreground=Int(args[^1]),background=args.Count==2?Int(args[0]):0;
        Console.ForegroundColor=ToConsoleColor(foreground);Console.BackgroundColor=ToConsoleColor(background);
    }
    private static ConsoleColor ToConsoleColor(int value)=>((value&8)!=0?(ConsoleColor)8:0)|((value&4)!=0?(ConsoleColor)4:0)|((value&2)!=0?(ConsoleColor)2:0)|((value&1)!=0?(ConsoleColor)1:0);
    private static int RunShell(string command){using var process=System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo{FileName=OperatingSystem.IsWindows()?"cmd.exe":"/bin/sh",ArgumentList={OperatingSystem.IsWindows()?"/c":"-c",command},UseShellExecute=false})??throw new Exception("could not start command interpreter");process.WaitForExit();return process.ExitCode;}
}
