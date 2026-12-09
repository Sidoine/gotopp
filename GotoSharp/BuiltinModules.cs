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
            module.RegisterFunction("MonNom",(_,_)=>Dns.GetHostName());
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

    internal sealed class FileStreamHandle
    {
        private TextReader? reader;
        private TextWriter? writer;
        private Stream? binaryStream;
        private bool ownsStream;
        private bool binary;
        public FileStreamHandle() { }
        public FileStreamHandle(TextReader value){reader=value;}
        public FileStreamHandle(TextWriter value){writer=value;}
        public bool EndOfFile=>reader?.Peek()<0;
        public bool IsOpen=>reader is not null||writer is not null;
        public double Size=>binaryStream is FileStream file?file.Length:0d;
        public void Open(IReadOnlyList<object?> args)
        {
            if(args.Count==0)throw new Exception("passez le nom du fichier en paramètre");
            Close();var path=ToText(args[0]);int access=args.Count>1?ToInt(args[1]):0;binary=args.Count>2&&ToInt(args[2])!=0;
            FileStream file;
            try{file=new FileStream(path,access==0?FileMode.Open:FileMode.Create,access==0?FileAccess.Read:FileAccess.Write,FileShare.Read);}
            catch(IOException){return;}
            binaryStream=file;ownsStream=true;
            if(access==0)reader=new StreamReader(file,Encoding.UTF8,true,1024,leaveOpen:true);
            else writer=new StreamWriter(file,new UTF8Encoding(false),1024,leaveOpen:true);
        }
        public object ReadText(IReadOnlyList<object?> args)
        {
            if(reader is null)return string.Empty;
            return reader.ReadLine()??string.Empty;
        }
        public object ReadNumber(IReadOnlyList<object?> args)
        {
            string value=reader?.ReadLine()??string.Empty;
            return (double)StandardFunctions.ParseIntegerPrefix(value);
        }
        public void WriteText(IReadOnlyList<object?> args)
        {
            if(writer is null)throw new Exception("fichier non ouvert en écriture");
            foreach(var value in args)writer.Write(ToText(value));writer.Flush();
        }
        public void Close()
        {
            if(ownsStream){writer?.Dispose();reader?.Dispose();binaryStream?.Dispose();}
            ownsStream=false;binaryStream=null;reader=null;writer=null;
        }
    }

    private sealed class DirectoryCursor
    {
        private string[] entries=[];
        private int index=-1;
        private string Current=>!IsFinished?entries[index]:string.Empty;
        public bool IsFinished=>index<0||index>=entries.Length;
        public string Name=>Path.GetFileName(Current);
        public bool IsDirectory=>!IsFinished&&Directory.Exists(Current);
        public double ModifiedTime=>IsFinished?0d:new DateTimeOffset(File.GetLastWriteTimeUtc(Current)).ToUnixTimeSeconds();
        public double Length=>IsFinished||IsDirectory?0d:new FileInfo(Current).Length;
        public void FindFirst(string directory)
        {
            try{entries=Directory.GetFileSystemEntries(directory).Where(path=>Path.GetFileName(path) is not ("." or "..")).ToArray();}
            catch(DirectoryNotFoundException){entries=[];}catch(UnauthorizedAccessException){entries=[];}
            index=entries.Length==0?entries.Length:0;
        }
        public void FindNext(){if(!IsFinished)index++;}
    }

    private sealed class SocketSock
    {
        private TcpClient? client;
        public SocketSock() { }
        public SocketSock(TcpClient accepted)=>client=accepted;
        private NetworkStream? Stream=>client?.Connected==true?client.GetStream():null;
        public void Connect(string host,int port){Close();client=new TcpClient();client.Connect(host,port);}
        public void Send(string value)
        {
            var stream=Stream??throw new Exception("la chaussette n'a pas été ouverte");var bytes=Encoding.UTF8.GetBytes(value);stream.Write(bytes);
        }
        public string Receive()
        {
            var stream=Stream??throw new Exception("la chaussette est fermée");var bytes=new byte[65536];int count=stream.Read(bytes,0,bytes.Length);
            if(count<=0)throw new Exception("Connexion interrompue");return Encoding.UTF8.GetString(bytes,0,count);
        }
        public string ReadLine()
        {
            var stream=Stream??throw new Exception("la chaussette est fermée");using var result=new MemoryStream();
            while(true){int value=stream.ReadByte();if(value<0)throw new Exception("Connexion interrompue");result.WriteByte((byte)value);if(value=='\n')return Encoding.UTF8.GetString(result.ToArray());}
        }
        public void Close(){client?.Dispose();client=null;}
    }

    private sealed class SocketShoe
    {
        private TcpListener? listener;
        public void Listen(int port){listener?.Stop();listener=new TcpListener(IPAddress.Any,port);listener.Start(3);}
        public TcpClient Accept()=>listener?.AcceptTcpClient()??throw new Exception("la chaussette n'a pas été tricotée");
    }
}
