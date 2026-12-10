namespace GotoPP;

internal static class Program
{
    public static int Main(string[] args)
    {
        try
        {
            string inputPath;IEnumerable<string> programArguments;int? guruLevel=null;string? projectPath=null;
            if(args.Length==0)
            {
                string defaultProject=Path.Combine(Environment.CurrentDirectory,GotoProjectFile.DefaultFileName);
                if(!File.Exists(defaultProject))throw new FileNotFoundException($"Aucun fichier source ni {GotoProjectFile.DefaultFileName} dans le répertoire courant",defaultProject);
                var project=GotoProjectFile.Load(defaultProject);inputPath=project.EntryPoint;programArguments=[];guruLevel=project.NiveauGourou;projectPath=project.ProjectPath;
            }
            else if(Path.GetExtension(args[0]).Equals(".yml",StringComparison.OrdinalIgnoreCase)||Path.GetExtension(args[0]).Equals(".yaml",StringComparison.OrdinalIgnoreCase))
            {
                var project=GotoProjectFile.Load(args[0]);inputPath=project.EntryPoint;programArguments=args.Skip(1);guruLevel=project.NiveauGourou;projectPath=project.ProjectPath;
            }
            else {inputPath=args[0];programArguments=args.Skip(1);}

            var modules=new GotoModuleRegistry();
            modules.LoadAssembliesFromDirectory(Path.Combine(AppContext.BaseDirectory,"modules"));
            modules.LoadAssembliesFromDirectory(Path.Combine(Environment.CurrentDirectory,"modules"));
            var compiled=Compiler.CompileFile(inputPath,modules,guruLevel,projectPath);
            new VirtualMachine(compiled,modules:modules,input:Console.In,error:Console.Error,arguments:programArguments).Run();
            return 0;
        }
        catch(Exception ex){Console.Error.WriteLine($"GOTO++: {ex.Message}");return 1;}
    }
}
