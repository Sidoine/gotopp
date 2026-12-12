using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace GotoPP;

/// <summary>Modules shipped with the C# runtime.</summary>
internal static class BuiltinModules
{
    public const string IoModuleName="__io";
    public const string StandardModuleName="standard";
    public const string SocksModuleName="chaussettes";

    public static void Register(GotoModuleRegistry registry)
    {
        registry.Register(IoModuleName,module=>
        {
            module.RegisterType("fichier",(_,_)=>new FileStreamHandle());
            /*AIDE fichier%OUVRIR
Ouvre un fichier en lecture ou écriture.
\param nom chaine Chemin du fichier.
\param acces entier 0 pour lire, non nul pour écrire.
\param binaire entier 1 pour le mode binaire.
*/
            module.RegisterMethod("fichier","OUVRIR",(_,instance,args)=>{((FileStreamHandle)instance).Open(args);return null;});
            module.RegisterMethod("fichier","LIREDUTEXTE",(_,instance,args)=>((FileStreamHandle)instance).ReadText(args));
            module.RegisterMethod("fichier","LIREUNNOMBRE",(_,instance,args)=>((FileStreamHandle)instance).ReadNumber(args));
            module.RegisterMethod("fichier","ECRIREDUTEXTE",(_,instance,args)=>{((FileStreamHandle)instance).WriteText(args);return null;});
            /*AIDE fichier%Fin
Indique si la fin du fichier a été atteinte.
\retour entier 1 à la fin du fichier, sinon 0.
*/
            module.RegisterMethod("fichier","Fin",(_,instance,_)=>((FileStreamHandle)instance).EndOfFile?1d:0d);
            module.RegisterMethod("fichier","fermer",(_,instance,_)=>{((FileStreamHandle)instance).Close();return null;});
            /*AIDE fichier%ChangeMode
Modifie le mode texte ou binaire du fichier.
\param mode entier 1 pour binaire, 0 pour texte.
*/
            module.RegisterMethod("fichier","ChangeMode",(_,_,_)=>null);
            /*AIDE fichier%TailleFichier
Renvoie la taille du fichier ouvert en octets.
\retour entier Taille, ou 0 si aucun flux fichier n'est ouvert.
*/
            module.RegisterMethod("fichier","TailleFichier",(_,instance,_)=>((FileStreamHandle)instance).Size);
        });

        registry.Register(StandardModuleName,module=>
        {
            /*AIDE Repertoire%ChercherPremier
            Ouvre un répertoire et se place sur son premier élément, en excluant . et .. .
            \param repertoire chaine Répertoire à parcourir.
            */
            module.RegisterType("Repertoire",(_,_)=>new DirectoryCursor());
            module.RegisterMethod("Repertoire","ChercherPremier",(_,instance,args)=>{((DirectoryCursor)instance).FindFirst(ToText(args[0]));return null;});
            /*AIDE Repertoire%ChercherSuivant
Passe à l'entrée suivante du répertoire.
*/
            module.RegisterMethod("Repertoire","ChercherSuivant",(_,instance,_)=>{((DirectoryCursor)instance).FindNext();return null;});
            /*AIDE Repertoire%LireNom
Renvoie le nom de l'entrée courante.
\retour chaine Nom du fichier ou répertoire.
*/
            module.RegisterMethod("Repertoire","LireNom",(_,instance,_)=>((DirectoryCursor)instance).Name);
            /*AIDE Repertoire%LireEstRepertoire
Indique si l'entrée courante est un répertoire.
\retour entier 1 si répertoire, sinon 0.
*/
            module.RegisterMethod("Repertoire","LireEstRepertoire",(_,instance,_)=>((DirectoryCursor)instance).IsDirectory?1d:0d);
            /*AIDE Repertoire%LireDateModif
Renvoie la date de modification de l'entrée au format UNIX.
\retour entier64 Secondes UNIX.
*/
            module.RegisterMethod("Repertoire","LireDateModif",(_,instance,_)=>((DirectoryCursor)instance).ModifiedTime);
            /*AIDE Repertoire%LireTaille
Renvoie la taille de l'entrée courante en octets.
\retour entier Taille, zéro pour un répertoire.
*/
            module.RegisterMethod("Repertoire","LireTaille",(_,instance,_)=>((DirectoryCursor)instance).Length);
            /*AIDE Repertoire%Fini
Indique si le parcours du répertoire est terminé.
\retour entier 1 si terminé, sinon 0.
*/
            module.RegisterMethod("Repertoire","Fini",(_,instance,_)=>((DirectoryCursor)instance).IsFinished?1d:0d);
        });

        registry.Register(SocksModuleName,module=>
        {
            module.RegisterType("Chaussette",(_,_)=>new SocketSock());
            module.RegisterType("Chaussure",(_,_)=>new SocketShoe());
            /*AIDE Chaussure%Cordonnier
Crée un serveur TCP sur le port indiqué.
\param port entier Port d'écoute.
\module chaussettes
*/
            module.RegisterMethod("Chaussure","Cordonnier",(_,instance,args)=>{((SocketShoe)instance).Listen(ToInt(args[0]));return null;});
            /*AIDE Chaussure%Chausser
Accepte une connexion entrante et renvoie la chaussette correspondante.
\retour Chaussette Instance connectée.
\module chaussettes
*/
            module.RegisterMethod("Chaussure","Chausser",(context,instance,_)=>context.CreateInstance("Chaussette",((SocketShoe)instance).Accept()));
            /*AIDE Chaussette%Tricoter
Se connecte à un serveur TCP.
\param nom chaine Nom d'hôte.
\param port entier Port distant.
\module chaussettes
*/
            module.RegisterMethod("Chaussette","Tricoter",(_,instance,args)=>{((SocketSock)instance).Connect(ToText(args[0]),ToInt(args[1]));return null;});
            /*AIDE Chaussette%Remplir
Envoie du texte sur la connexion TCP.
\param texte chaine Données envoyées.
\module chaussettes
*/
            module.RegisterMethod("Chaussette","Remplir",(_,instance,args)=>{((SocketSock)instance).Send(ToText(args[0]));return null;});
            /*AIDE Chaussette%Vider
Lit des données de la connexion TCP.
\retour chaine Données reçues.
\module chaussettes
*/
            module.RegisterMethod("Chaussette","Vider",(_,instance,_)=>((SocketSock)instance).Receive());
            /*AIDE Chaussette%LireLigne
Lit une ligne sur la connexion TCP.
\retour chaine Ligne reçue.
\module chaussettes
*/
            module.RegisterMethod("Chaussette","LireLigne",(_,instance,_)=>((SocketSock)instance).ReadLine());
            /*AIDE Chaussette%Fermer
Ferme la connexion TCP.
\module chaussettes
*/
            module.RegisterMethod("Chaussette","Fermer",(_,instance,_)=>{((SocketSock)instance).Close();return null;});
            /*AIDE MonNom
Renvoie le nom d'hôte de la machine.
\retour chaine Nom d'hôte.
\module chaussettes
*/
            module.RegisterFunction("MonNom",(_,_)=>Dns.GetHostName());
            /*AIDE ResoudreIPvQ
Résout un nom d'hôte en adresse IPv4 encodée en entier.
\param nom chaine Nom d'hôte.
\retour entier Adresse IPv4.
\module chaussettes
*/
            module.RegisterFunction("ResoudreIPvQ",(_,args)=>
            {
                var address=Dns.GetHostAddresses(ToText(args[0])).FirstOrDefault(a=>a.AddressFamily==AddressFamily.InterNetwork)
                    ??throw new Exception("Impossible de trouver le nom d'hôte");
                return (double)BitConverter.ToInt32(address.GetAddressBytes(),0);
            });
        });
    }

    private static string ToText(object? value)=>value switch{CharacterValue c=>c.Value.ToString(),ChanceValue c=>c.Value.ToString("F6",CultureInfo.InvariantCulture),_=>Convert.ToString(value,CultureInfo.InvariantCulture)??string.Empty};
    private static int ToInt(object? value)=>Convert.ToInt32(value is ChanceValue c?c.Value:value,CultureInfo.InvariantCulture);

}
