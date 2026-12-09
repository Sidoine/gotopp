using System.Globalization;
using GotoPP;

var functions=BuiltinFunctionRegistry.CreateDefault();
functions.Register("DOUBLE",(_,arguments)=>Convert.ToDouble(arguments[0],CultureInfo.InvariantCulture)*2);
var source="answer=DOUBLE(*(21))\nGOTOPRINT(&answer)\n";
using var output=new StringWriter(CultureInfo.InvariantCulture);
new VirtualMachine(Compiler.Compile(source),output,functions).Run();
if(output.ToString()!="42"+Environment.NewLine)
{
    Console.Error.WriteLine($"Expected custom function output 42, got [{output}]");
    return 1;
}
functions.Register("DOUBLE",(_,arguments)=>Convert.ToDouble(arguments[0],CultureInfo.InvariantCulture)*3);
using var replacedOutput=new StringWriter(CultureInfo.InvariantCulture);
new VirtualMachine(Compiler.Compile(source),replacedOutput,functions).Run();
if(replacedOutput.ToString()!="63"+Environment.NewLine)
{
    Console.Error.WriteLine($"Expected replaced function output 63, got [{replacedOutput}]");
    return 1;
}
Console.WriteLine("PASS: host can register and replace builtins");

var standardSource="number=ENTREUNNOMBRE()\ntext=ENTRETONTEXTE()\nGOTOPRINTDUTEXTE(&number)\nGOTOPRINTDUTEXTE(&text)\nMontrerCurseur(*(0))\nMontrerCurseur(*(1))\n";
using var numberInput=new StringReader(" -12suffix"+Environment.NewLine+"hello from stdin"+Environment.NewLine);
using var consoleOutput=new StringWriter(CultureInfo.InvariantCulture);
var cursorChanges=new List<bool>();
new VirtualMachine(Compiler.Compile(standardSource),consoleOutput,input:numberInput,setCursorVisible:cursorChanges.Add).Run();
if(consoleOutput.ToString()!="-12hello from stdin"||!cursorChanges.SequenceEqual([false,true]))
{
    Console.Error.WriteLine($"Standard console functions mismatch: output=[{consoleOutput}], cursor=[{string.Join(",",cursorChanges)}]");
    return 1;
}
Console.WriteLine("PASS: standard input and cursor functions work without GOTOMODULE");

var modules=new GotoModuleRegistry();
modules.Register("demo",module=>
{
    module.RegisterFunction("DOUBLEFROMMODULE",(_,arguments)=>Convert.ToDouble(arguments[0],CultureInfo.InvariantCulture)*2);
    module.RegisterType("Counter",(_,_)=>new Counter());
    module.RegisterMethod("Counter","Add",(_,instance,arguments)=>
    {
        var counter=(Counter)instance;counter.Value+=Convert.ToInt32(arguments[0],CultureInfo.InvariantCulture);return counter.Value;
    });
    module.RegisterMethod("Counter","Get",(_,instance,_)=>((Counter)instance).Value);
});
var moduleSource="GOTOMODULE demo\nCounter c\nc@Add(*(4))\nanswer=DOUBLEFROMMODULE(*(21))\nGOTOPRINTDUTEXTE(&answer)\nGOTOPRINTDUTEXTE(c@Get())\n";
using var moduleOutput=new StringWriter(CultureInfo.InvariantCulture);
new VirtualMachine(Compiler.Compile(moduleSource,modules),moduleOutput,modules:modules).Run();
if(moduleOutput.ToString()!="424")
{
    Console.Error.WriteLine($"Expected managed module output 424, got [{moduleOutput}]");
    return 1;
}
Console.WriteLine("PASS: GOTOMODULE loads managed module functions and troupeau types");

var ioModules=new GotoModuleRegistry();
var ioSource="GOTOPRINTDUTEXTE(&parametre<*(0)>)\nline=entreestd@LIREDUTEXTE()\nGOTOPRINTDUTEXTE(&line)\nsortiestd@ECRIREDUTEXTE(«stdout»)\nerreurstd@ECRIREDUTEXTE(«stderr»)\n";
using var programOutput=new StringWriter(CultureInfo.InvariantCulture);
using var standardInput=new StringReader("input line"+Environment.NewLine);
using var standardOutput=new StringWriter(CultureInfo.InvariantCulture);
using var standardError=new StringWriter(CultureInfo.InvariantCulture);
new VirtualMachine(Compiler.Compile(ioSource,ioModules),programOutput,modules:ioModules,input:standardInput,error:standardError,arguments:["first-arg"]).Run();
if(programOutput.ToString()!="first-arginput linestdout"||standardOutput.ToString()!=""||standardError.ToString()!="stderr")
{
    Console.Error.WriteLine($"Predefined I/O globals mismatch: output=[{programOutput}], stdout=[{standardOutput}], stderr=[{standardError}]");
    return 1;
}
Console.WriteLine("PASS: predefined argument and standard stream variables");

var socks=new GotoModuleRegistry();
var socksSource="GOTOMODULE chaussettes\nChaussette sock\nChaussure shoe\nname=MonNom()\nGOTOPRINTDUTEXTE(&name)\n";
using var socksOutput=new StringWriter(CultureInfo.InvariantCulture);
new VirtualMachine(Compiler.Compile(socksSource,socks),socksOutput,modules:socks).Run();
if(string.IsNullOrWhiteSpace(socksOutput.ToString()))
{
    Console.Error.WriteLine("The internal chaussettes module did not return the host name");
    return 1;
}
Console.WriteLine("PASS: internal chaussettes module types and functions");

var listingDirectory=Path.Combine(Path.GetTempPath(),"gotopp-standard-module-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(listingDirectory);File.WriteAllText(Path.Combine(listingDirectory,"only.txt"),"ok");
try
{
    var portablePath=listingDirectory.Replace('\\','/');var directorySource=$"Repertoire rep\nrep@ChercherPremier(«{portablePath}»)\nGOTOPRINTDUTEXTE(rep@LireNom())\nGOTOPRINTDUTEXTE(rep@Fini())\n";
    var standardModules=new GotoModuleRegistry();using var directoryOutput=new StringWriter(CultureInfo.InvariantCulture);
    new VirtualMachine(Compiler.Compile(directorySource,standardModules),directoryOutput,modules:standardModules).Run();
    if(directoryOutput.ToString()!="only.txt0")
    {
        Console.Error.WriteLine($"Standard Repertoire module mismatch: [{directoryOutput}]");
        return 1;
    }
}
finally{Directory.Delete(listingDirectory,true);}
Console.WriteLine("PASS: standard Repertoire module works without GOTOMODULE");

var testRoot=Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../.."));
var defaultsProject=GotoProjectFile.Load(Path.Combine(testRoot,"tests/projects/default-discovery/majeur.yml"));
if(defaultsProject.EntryPoint!=Path.GetFullPath(Path.Combine(testRoot,"tests/projects/default-discovery/majeur.gpp"))||defaultsProject.NiveauGourou!=3||defaultsProject.Version!="pi")
{
    Console.Error.WriteLine($"The GOTO++ project defaults are incorrect: entry=[{defaultsProject.EntryPoint}], guru={defaultsProject.NiveauGourou}, version={defaultsProject.Version}, root=[{testRoot}]");
    return 1;
}
var configuredProject=GotoProjectFile.Load(Path.Combine(testRoot,"tests/projects/explicit-file/project.yml"));
if(configuredProject.EntryPoint!=Path.GetFullPath(Path.Combine(testRoot,"tests/projects/explicit-file/src/main.gpp"))||configuredProject.NiveauGourou!=0||configuredProject.Version!="pi")
{
    Console.Error.WriteLine("The explicit GOTO++ project settings or relative entry point are incorrect");
    return 1;
}
Console.WriteLine("PASS: GOTO++ YAML project defaults and settings");

foreach(var guruSource in new[]{"AUTOGOTOZ *(1)\nAC\n","niveaugourou 2\nGOTOPASMALIN %missing\n","niveaugourou 3\ntroupeau Forbidden\nfintroupeau\n"})
{
    try
    {
        Compiler.Compile(guruSource);
        Console.Error.WriteLine("Expected compiler to enforce niveaugourou keyword restrictions");
        return 1;
    }
    catch(Exception error) when(error.Message.Contains("unavailable at guru level",StringComparison.Ordinal)) { }
}
Console.WriteLine("PASS: niveaugourou restricts keywords by compiler level");
try
{
    Compiler.Compile("pastrespermissif\nimplicit=*(5)\n");
    Console.Error.WriteLine("Expected pastrespermissif to reject an undeclared variable");
    return 1;
}
catch (Exception error) when (error.Message.Contains("must be declared before use",StringComparison.Ordinal))
{
    Console.WriteLine("PASS: pastrespermissif rejects undeclared variables");
}
return 0;

sealed class Counter { public int Value { get; set; } }
