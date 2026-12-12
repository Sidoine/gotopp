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

var predefinedSource="colonie! c\nc<«clef»>=*(42)\nGOTOPRINTDUTEXTE(&c<«clef»>)\nGOTOPRINTDUTEXTE(c@Count)\nmachineapingouin! m\nm=%target\nGOTOPRINTDUTEXTE(&m@Name)\nGOTOFIN\n§target GOTOFIN\n";
using var predefinedOutput=new StringWriter(CultureInfo.InvariantCulture);
new VirtualMachine(Compiler.Compile(predefinedSource),predefinedOutput).Run();
if(predefinedOutput.ToString()!="421target")
{
    Console.Error.WriteLine($"Predefined colonie/machineapingouin values mismatch: [{predefinedOutput}]");return 1;
}
Console.WriteLine("PASS: predefined colonie hash table and machine opcode reference");

var pingouinUnionSource="pingouin entier=*(12)\npingouin chance=?1,5\npingouin texte=«ok»\ncolonie! table\npingouin hachage=table\nmachineapingouin! machine\nmachine=%cible\npingouin etiquette=machine\nbebepingouin! bebe\nbebe=BEBEPINGOUIN\npingouin reference=bebe\nGOTOPRINTDUTEXTE(bebe@Description)\nGOTOFIN\n§cible GOTOFIN\n";
using var pingouinUnionOutput=new StringWriter(CultureInfo.InvariantCulture);
new VirtualMachine(Compiler.Compile(pingouinUnionSource),pingouinUnionOutput).Run();
if(pingouinUnionOutput.ToString()!="baby penguin")
{
    Console.Error.WriteLine($"A CLR baby reference should retain its reference behavior: [{pingouinUnionOutput}]");return 1;
}
Compiler.Compile("pingouin logique=*(1) eg *(1)\n",initialGuruLevel:0);
try
{
    Compiler.Compile("troupeau Autre\nfintroupeau\nAutre instance\npingouin valeur\nvaleur=instance\n");
    Console.Error.WriteLine("Expected pingouin union to reject a user troupeau not listed among its built-in alternatives");return 1;
}
catch(Exception error) when(error.Message.Contains("cannot assign Autre to valeur of type pingouin",StringComparison.Ordinal)) { }
try
{
    Compiler.Compile("entier! cible\npingouin source=«texte»\ncible=source\n");
    Console.Error.WriteLine("Expected a pingouin union to be rejected where a specific CLR alternative is required");return 1;
}
catch(Exception error) when(error.Message.Contains("cannot assign pingouin to cible of type entier",StringComparison.Ordinal)) { }
Console.WriteLine("PASS: pingouin is the union of built-in values, machine labels, colonies, and baby references");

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
var typedRecordSource = "niveaugourou 2\ntroupeau Compteur\npingouin total\nmachineapingouins Ajouter\nfintroupeau\nCompteur c\nc@Ajouter(*(4))\nGOTOFIN\n§Ajouter:ASV(x):Compteur\ntotal=+&x\nAPLUS\n";
Compiler.Compile(typedRecordSource);
Console.WriteLine("PASS: declared troupeau methods and arguments are statically resolved");
var sourceNamespaceRoot=Path.Combine(Path.GetTempPath(),"gotopp-type-namespace-"+Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(Path.Combine(sourceNamespaceRoot,"tututu"));
try
{
    var projectFile=Path.Combine(sourceNamespaceRoot,"majeur.yml");
    File.WriteAllText(projectFile,"entree: tututu/bonjour.gpp\nniveaugourou: 2\n");
    var namespaceSource="troupeau Pingouin\npingouin nom\nfintroupeau\nPingouin! p\np@nom=«Gaston»\nGOTOPRINTDUTEXTE(&p@nom)\n";
    var entry=Path.Combine(sourceNamespaceRoot,"tututu","bonjour.gpp");File.WriteAllText(entry,namespaceSource);
    var namespaced=Compiler.CompileFile(entry,initialGuruLevel:2,projectPath:projectFile);
    string expectedNamespace=Path.GetFileName(sourceNamespaceRoot).Replace('-','_')+".tututu.bonjour.Pingouin";
    if(namespaced.GotoTypeNames.Count!=1||namespaced.GotoTypeNames.Single()!=expectedNamespace)
    {
        Console.Error.WriteLine($"Project source namespace was not attached to its troupeau: expected [{expectedNamespace}], got [{string.Join(", ",namespaced.GotoTypeNames)}]");return 1;
    }
    using var namespacedOutput=new StringWriter(CultureInfo.InvariantCulture);
    new VirtualMachine(namespaced,namespacedOutput).Run();
    if(namespacedOutput.ToString()!="Gaston")
    {
        Console.Error.WriteLine($"Type! failed to instantiate its source troupeau: [{namespacedOutput}]");return 1;
    }
    var standalone=Path.Combine(sourceNamespaceRoot,"bonjour.gpp");File.WriteAllText(standalone,namespaceSource);
    var standaloneProgram=Compiler.CompileFile(standalone,initialGuruLevel:2);
    if(!standaloneProgram.GotoTypeNames.Contains("bonjour.Pingouin",StringComparer.Ordinal))
    {
        Console.Error.WriteLine($"Standalone file namespace should be bonjour: {string.Join(", ",standaloneProgram.GotoTypeNames)}");return 1;
    }
}
finally { Directory.Delete(sourceNamespaceRoot,true); }
Console.WriteLine("PASS: Type ! resolves source troupeaux under project file namespaces");
var clrFieldSource="troupeau test\nentier! a\nfintroupeau\ntest t\nt@a=*(12)\nGOTOPRINTDUTEXTE(&t@a)\n";
using var clrFieldOutput=new StringWriter(CultureInfo.InvariantCulture);
new VirtualMachine(Compiler.Compile(clrFieldSource),clrFieldOutput).Run();
if(clrFieldOutput.ToString()!="12")
{
    Console.Error.WriteLine($"A CLR-typed troupeau property should store an Int32 and print as 12: [{clrFieldOutput}]");return 1;
}
try
{
    Compiler.Compile("troupeau test\nentier! a\nfintroupeau\ntest t\nt@a=«texte»\n");
    Console.Error.WriteLine("Expected assigning text to an Int32 troupeau property to fail at compile time");return 1;
}
catch(Exception error) when(error.Message.Contains("cannot assign chaine to a of type entier",StringComparison.Ordinal)) { }
Console.WriteLine("PASS: CLR-typed troupeau properties are initialized and checked");
var constantSource="bush answer = *(1) + *(2)\nGOTOPRINTDUTEXTE() answer\n";
using var constantOutput=new StringWriter(CultureInfo.InvariantCulture);
new VirtualMachine(Compiler.Compile(constantSource),constantOutput).Run();
if(constantOutput.ToString()!="3")
{
    Console.Error.WriteLine($"A bush integer expression should be folded to 3: [{constantOutput}]");return 1;
}
try { Compiler.Compile("bush answer = *(1) + *(2)\nanswer=*(4)\n");Console.Error.WriteLine("Expected bush constants to reject reassignment");return 1; }
catch(Exception error) when(error.Message.Contains("cannot assign to constant answer",StringComparison.Ordinal)) { }
Console.WriteLine("PASS: bush constants fold integer arithmetic and reject reassignment");
foreach(var anonymousSource in new[]
{
    "UnTroupeau = troupeau\npingouin a\npingouin b\nfintroupeau\nUnTroupeau@a=*(12)\nUnTroupeau@b=*(30)\nGOTOPRINTDUTEXTE(&UnTroupeau@a)\nGOTOPRINTDUTEXTE(&UnTroupeau@b)\n",
    "UnTroupeau = pingouin a avec pingouin b\nUnTroupeau@a=*(12)\nUnTroupeau@b=*(30)\nGOTOPRINTDUTEXTE(&UnTroupeau@a)\nGOTOPRINTDUTEXTE(&UnTroupeau@b)\n"
})
{
    using var anonymousOutput=new StringWriter(CultureInfo.InvariantCulture);
    new VirtualMachine(Compiler.Compile(anonymousSource),anonymousOutput).Run();
    if(anonymousOutput.ToString()!="1230")
    {
        Console.Error.WriteLine($"Anonymous troupeau declaration mismatch: [{anonymousOutput}]");return 1;
    }
}
Console.WriteLine("PASS: anonymous troupeaux support block and avec declarations");
Compiler.Compile("niveaugourou 2\ntroupeau Item\n:# pingouin secret\n:| entier! protectedValue\nmachineapingouins ReadSecret\nfintroupeau\n§ReadSecret:ASV():Item\nmonpitipingouin@secret=*(1)\nAPLUS\n");
foreach(var (visibilitySource,expectedVisibility) in new[]
{
    ("niveaugourou 2\ntroupeau Item\n:# pingouin secret\nfintroupeau\nItem item\nitem@secret=*(1)\n","private"),
    ("niveaugourou 2\ntroupeau Item\n:| pingouin secret\nfintroupeau\nItem item\nitem@secret=*(1)\n","protected")
})
{
    try { Compiler.Compile(visibilitySource); Console.Error.WriteLine($"Expected {expectedVisibility} property access to fail outside its type"); return 1; }
    catch(Exception error) when(error.Message.Contains($"is {expectedVisibility}",StringComparison.Ordinal)) { }
}
Console.WriteLine("PASS: private and protected GOTO++ properties restrict typed access");
Compiler.Compile("niveaugourou 2\ntroupeau Base\nfintroupeau\ntroupeau Child:Base\npingouin field\nfintroupeau\nBase parent\nChild child\nparent=child\n");
Console.WriteLine("PASS: derived troupeau values can be assigned to base-typed variables");
var interfaceSource="troupeau Alpha\nentier! commun\npingouin priveAlpha\nmachineapingouins Faire\nfintroupeau\ntroupeau Beta\nentier! commun\nchaine priveBeta\nmachineapingouins Faire\nfintroupeau\ntroupeau Gamma\nentier! commun\nbooleen priveGamma\nmachineapingouins Faire\nfintroupeau\nAlphaOuBeta = Alpha ou Beta\nAlphaOuGamma = Alpha ou Gamma\nCommun = AlphaOuBeta ou AlphaOuGamma\nAlpha alpha\nBeta beta\nCommun! commun\ncommun=alpha\ncommun@commun=*(23)\ncommun@Faire()\nGOTOPRINTDUTEXTE(&commun@commun)\nGOTOFIN\n§Faire:ASV():Alpha\nAPLUS\n§Faire:ASV():Beta\nAPLUS\n§Faire:ASV():Gamma\nAPLUS\n";
using var interfaceOutput=new StringWriter(CultureInfo.InvariantCulture);
new VirtualMachine(Compiler.Compile(interfaceSource),interfaceOutput).Run();
if(interfaceOutput.ToString()!="23")
{
    Console.Error.WriteLine($"Generated interface common property did not dispatch to its GOTO++ instance: [{interfaceOutput}]");return 1;
}
try
{
    Compiler.Compile("troupeau Alpha\nentier! commun\npingouin priveAlpha\nfintroupeau\ntroupeau Beta\nentier! commun\nchaine priveBeta\nfintroupeau\nCommun = Alpha ou Beta\nCommun! commun\ncommun@priveAlpha=*(1)\n");
    Console.Error.WriteLine("Expected generated interface to exclude non-common properties");return 1;
}
catch(Exception error) when(error.Message.Contains("no property priveAlpha",StringComparison.Ordinal)) { }
Console.WriteLine("PASS: type unions generate structural interfaces, including interface operands");
var compositionSource=File.ReadAllText(Path.Combine(testRoot,"tests/cases/type_composition.gpp"));
using var compositionOutput=new StringWriter(CultureInfo.InvariantCulture);
new VirtualMachine(Compiler.Compile(compositionSource),compositionOutput).Run();
if(compositionOutput.ToString()!="37ok9x"){Console.Error.WriteLine($"Class composition did not retain both same-name methods: [{compositionOutput}]");return 1;}
foreach(var (compositionInvalidSource,expected) in new[]
{
    ("troupeau B\nfintroupeau\ntroupeau C\nfintroupeau\nI=B ou C\nA=I et B\n","I is an interface"),
    ("troupeau B\nfintroupeau\ntroupeau C\nfintroupeau\nI=B ou C\nA=B et I\n","I is an interface"),
    ("troupeau Un\nfintroupeau\ntroupeau Deux\nfintroupeau\ntroupeau B\nUn valeur\nfintroupeau\ntroupeau C\nDeux valeur\nfintroupeau\nA=B et C\n","conflicting property valeur")
})
{
    try{Compiler.Compile(compositionInvalidSource);Console.Error.WriteLine($"Expected `et` type composition to reject [{expected}]");return 1;}
    catch(Exception error) when(error.Message.Contains(expected,StringComparison.Ordinal)) { }
}
Console.WriteLine("PASS: `et` creates a class with distinct inherited method identities and rejects interfaces/conflicts");
foreach(var (overloadSource,expected) in new[]
{
    ("troupeau X\nfintroupeau\nX item\nanswer=%choose(item)\nGOTOFIN\n§choose:ASV(value zap entier)\nREGOTO *(1)\nAPLUS\n§choose:ASV(value zap chaine)\nREGOTO *(2)\nAPLUS\n","no overload of function choose accepts these argument types"),
    ("answer=%choose(*(1))\nGOTOFIN\n§choose:ASV(value zap entier)\nREGOTO *(1)\nAPLUS\n§choose:ASV(other)\nREGOTO *(2)\nAPLUS\n","ambiguous call to function choose"),
    ("troupeau X\npingouin valeur\nmachineapingouins Set\nfintroupeau\nX item\nitem@Set(*(1))\nGOTOFIN\n§Set:ASV(value zap entier):X\nvaleur=value\nAPLUS\n§Set:ASV(other):X\nvaleur=other\nAPLUS\n","ambiguous method X@Set")
})
{
    try{Compiler.Compile(overloadSource);Console.Error.WriteLine($"Expected overload resolution error containing [{expected}]");return 1;}
    catch(Exception error) when(error.Message.Contains(expected,StringComparison.Ordinal)) { }
}
Console.WriteLine("PASS: overload resolution rejects incompatible and ambiguous calls");

foreach (var (typeErrorSource, expected) in new[]
{
    ("niveaugourou 2\ntroupeau Item\npingouin name\nfintroupeau\nItem item\nitem@missing=*(1)\n", "no property missing"),
    ("niveaugourou 2\ntroupeau Item\nmachineapingouins Act\nfintroupeau\nItem item\nitem@missing()\n", "no method or callable property missing"),
    ("niveaugourou 2\ntroupeau Item\nmachineapingouins Act\nfintroupeau\nItem item\nitem@Act(*(1))\nGOTOFIN\n§Act:ASV():Item\nAPLUS\n", "has no overload with 1 argument(s)"),
    ("niveaugourou 2\ntroupeau Item\nfintroupeau\ntroupeau Other\nfintroupeau\nItem item\nOther other\nitem=other\n", "cannot assign Other to item of type Item")
    ,("niveaugourou 2\ntroupeau Alpha\nfintroupeau\ntroupeau Beta\nfintroupeau\nCommun = Alpha ou Beta\nCommun direct\n", "interface")
})
{
    try
    {
        Compiler.Compile(typeErrorSource);
        Console.Error.WriteLine($"Expected static type error containing [{expected}]");
        return 1;
    }
    catch (Exception error) when (error.Message.Contains(expected, StringComparison.Ordinal)) { }
}
Console.WriteLine("PASS: invalid troupeau properties, methods, arity, and assignments fail at compile time");

// Inferred pingouin values intentionally keep JavaScript-like dynamic member access.
Compiler.Compile("dynamic=*(1)\ndynamic@notStaticallyKnown()\n");
Console.WriteLine("PASS: inferred pingouin variables remain dynamically typed");

var clrTypes = new GotoModuleRegistry();
clrTypes.RegisterClrType<InteropCounter>("CompteurClr");
clrTypes.RegisterClrType<InteropPoint>("PointClr");
clrTypes.RegisterClrType<InteropBase>("BaseClr");
clrTypes.RegisterClrType<InteropDerived>("DerivedClr");
var clrSource = "CompteurClr ! compteur(*(7))\ncompteur@Add(*(5))\nGOTOPRINTDUTEXTE(&compteur@Value)\nPointClr ! point\npoint@X=*(9)\nGOTOPRINTDUTEXTE(&point@X)\n";
using var clrOutput = new StringWriter(CultureInfo.InvariantCulture);
new VirtualMachine(Compiler.Compile(clrSource, clrTypes), clrOutput, modules: clrTypes).Run();
if (clrOutput.ToString() != "129")
{
    Console.Error.WriteLine($"CLR classes and structs did not behave as expected: [{clrOutput}]");
    return 1;
}
Console.WriteLine("PASS: Type ! variable creates CLR classes and structs with reflected members");
var builtinScalarSource="entier! toto\nGOTOPRINTDUTEXTE(&toto)\nGOTOPRINTDUTEXTE(toto@ToString())\ntoto=*(42)\nGOTOPRINTDUTEXTE(&toto)\nGOTOPRINTDUTEXTE(toto+*(1))\nchaine! texte\ntexte=«ok»\nGOTOPRINTDUTEXTE(texte@ToUpper())\n";
using var builtinScalarOutput=new StringWriter(CultureInfo.InvariantCulture);
new VirtualMachine(Compiler.Compile(builtinScalarSource),builtinScalarOutput).Run();
if(builtinScalarOutput.ToString()!="004243OK")
{
    Console.Error.WriteLine($"Built-in scalar CLR mappings did not preserve their CLR types: [{builtinScalarOutput}]");return 1;
}
Console.WriteLine("PASS: built-in scalar bang declarations use CLR types and preserve typed assignments");
var postfixAssignment="a=*(3) *(2) +\nGOTOPRINTDUTEXTE(&a)\n";
using var postfixAssignmentOutput=new StringWriter(CultureInfo.InvariantCulture);
new VirtualMachine(Compiler.Compile(postfixAssignment),postfixAssignmentOutput).Run();
if(postfixAssignmentOutput.ToString()!="5")
{
    Console.Error.WriteLine($"Postfix operations in assignment expressions should evaluate to 5: [{postfixAssignmentOutput}]");return 1;
}
Console.WriteLine("PASS: postfix stack operations work in assignment expressions");
var chainedPostfix="a=*(3) *(5) *(2) + +\nGOTOPRINTDUTEXTE(&a)\n";
using var chainedPostfixOutput=new StringWriter(CultureInfo.InvariantCulture);
new VirtualMachine(Compiler.Compile(chainedPostfix),chainedPostfixOutput).Run();
if(chainedPostfixOutput.ToString()!="10")
{
    Console.Error.WriteLine($"A valid chained postfix expression should evaluate to 10: [{chainedPostfixOutput}]");return 1;
}
try
{
    Compiler.Compile("a=*(3) *(5) *(2) + + +\n");
    Console.Error.WriteLine("Expected postfix stack underflow to be rejected during compilation");return 1;
}
catch(Exception error) when(error.Message.Contains("postfix operator + requires two stack values",StringComparison.Ordinal)) { }
Console.WriteLine("PASS: postfix stack underflow is rejected during compilation");
try
{
    Compiler.Compile("entier! a\na=*(3) «Ceci est du texte» *(2) + +\n");
    Console.Error.WriteLine("Expected a string-valued postfix expression to fail when assigned to an Int32 variable");return 1;
}
catch(Exception error) when(error.Message.Contains("cannot assign chaine to a of type entier",StringComparison.Ordinal)) { }
Console.WriteLine("PASS: postfix expression types are checked before CLR assignment");
var postfixPrint="a=*(3) *(5) +\n&a GOTOPRINTDUTEXTE()\n";
using var postfixPrintOutput=new StringWriter(CultureInfo.InvariantCulture);
new VirtualMachine(Compiler.Compile(postfixPrint),postfixPrintOutput).Run();
if(postfixPrintOutput.ToString()!="8")
{
    Console.Error.WriteLine($"A low-priority function after its reference argument should print 8: [{postfixPrintOutput}]");return 1;
}
var babyReferenceSource="a=BEBEPINGOUIN\n&a=*(3)\n&a=*(5)\n&a GOTOPRINTDUTEXTE()\nGOTOPRINTDUTEXTE() &a#\n";
using var babyReferenceOutput=new StringWriter(CultureInfo.InvariantCulture);
new VirtualMachine(Compiler.Compile(babyReferenceSource),babyReferenceOutput).Run();
if(babyReferenceOutput.ToString()!="55")
{
    Console.Error.WriteLine($"Reference assignment must update the baby while leaving its reference in a: [{babyReferenceOutput}]");return 1;
}
Console.WriteLine("PASS: reference assignments update the baby without replacing its reference variable");
var clrNamedScalar="System.Int32! compteur\ncompteur=*(7)\nGOTOPRINTDUTEXTE(compteur@ToString())\n";
using var clrNamedOutput=new StringWriter(CultureInfo.InvariantCulture);
new VirtualMachine(Compiler.Compile(clrNamedScalar),clrNamedOutput).Run();
if(clrNamedOutput.ToString()!="7")
{
    Console.Error.WriteLine($"The CLR scalar full name did not map to Int32: [{clrNamedOutput}]");return 1;
}
try
{
    Compiler.Compile("entier! toto\ntoto=«pas un entier»\n");
    Console.Error.WriteLine("Expected an incompatible assignment to an entier CLR variable to fail at compile time");return 1;
}
catch(Exception error) when(error.Message.Contains("cannot assign chaine to toto of type entier",StringComparison.Ordinal)) { }
var qualifiedClrSource = "System.Text.StringBuilder ! builder\nbuilder@Append(«namespaced» )\nGOTOPRINTDUTEXTE(&builder@ToString())\n";
clrTypes.RegisterClrType<System.Text.StringBuilder>();
using var qualifiedClrOutput = new StringWriter(CultureInfo.InvariantCulture);
new VirtualMachine(Compiler.Compile(qualifiedClrSource, clrTypes), qualifiedClrOutput, modules: clrTypes).Run();
if(qualifiedClrOutput.ToString()!="namespaced")
{
    Console.Error.WriteLine($"Qualified CLR type name failed: [{qualifiedClrOutput}]");
    return 1;
}
Console.WriteLine("PASS: fully qualified CLR type names are accepted");
try
{
    Compiler.Compile("result=%needsInteger(«bad»)\nGOTOFIN\n§needsInteger:ASV(value zap entier)\nREGOTO &value\nAPLUS\n");
    Console.Error.WriteLine("Expected a typed ASV parameter to reject a statically incompatible argument");return 1;
}
catch(Exception error) when(error.Message.Contains("cannot assign chaine to parameter value",StringComparison.Ordinal)) { }
try
{
    Compiler.Compile("troupeau Compte\npingouin valeur\nberger:ASV(initial zap entier)\nvaleur=initial\nAPLUS\nfintroupeau\nCompte c = BEBE Compte(«bad»)\n");
    Console.Error.WriteLine("Expected a typed inline berger parameter to reject an incompatible argument");return 1;
}
catch(Exception error) when(error.Message.Contains("cannot assign chaine to parameter initial",StringComparison.Ordinal)) { }
try
{
    Compiler.Compile("troupeau Compte\npingouin valeur\nmachineapingouin:ASV(ajout zap entier)\nvaleur=ajout\nAPLUS\nfintroupeau\nCompte c\nc@machineapingouin(«bad»)\n");
    Console.Error.WriteLine("Expected a typed inline machineapingouin parameter to reject an incompatible argument");return 1;
}
catch(Exception error) when(error.Message.Contains("cannot assign chaine to parameter ajout",StringComparison.Ordinal)) { }
Console.WriteLine("PASS: zap-typed parameters reject statically incompatible calls at compile time");
Compiler.Compile("BaseClr ! parent\nDerivedClr ! child\nparent=child\n", clrTypes);
Console.WriteLine("PASS: CLR-derived instances are assignable to registered base classes");

foreach (var (clrErrorSource, expected) in new[]
{
    ("CompteurClr compteur(*(1))\n", "must be declared with `!`"),
    ("CompteurClr ! compteur(*(1))\ncompteur@Missing()\n", "no method or callable property Missing"),
    ("CompteurClr ! compteur(*(1))\ncompteur@Add(«bad»)\n", "no overload of CLR method CompteurClr@Add accepts these argument types"),
    ("CompteurClr ! compteur(*(1))\ncompteur@Value=«bad»\n", "cannot assign chaine to Value of type entier")
})
{
    try
    {
        Compiler.Compile(clrErrorSource, clrTypes);
        Console.Error.WriteLine($"Expected CLR type error containing [{expected}]");
        return 1;
    }
    catch (Exception error) when (error.Message.Contains(expected, StringComparison.Ordinal)) { }
}
Console.WriteLine("PASS: invalid CLR members, argument types, and property assignments fail at compile time");

var typeTestSource="troupeau Personne\npingouin nom\npingouin age\nfintroupeau\ncolonie! candidat\ncandidat[«nom»]=«Ada»\ncandidat[«age»]=*(37)\ncandidat[«extra»]=«ignore»\nGOTOZAP Personne candidat\nGOTOPRINTDUTEXTE(candidat@nom)\ncandidat@age=*(38)\nPAZ\nGOTOPRINTDUTEXTE(candidat[«age»])\n";
using var typeTestOutput=new StringWriter(CultureInfo.InvariantCulture);
new VirtualMachine(Compiler.Compile(typeTestSource),typeTestOutput).Run();
if(typeTestOutput.ToString()!="Ada38")
{
    Console.Error.WriteLine($"GOTOZAP structural colony test failed: [{typeTestOutput}]");return 1;
}
var failedTypeTestSource="troupeau Personne\npingouin nom\npingouin age\nfintroupeau\ncolonie! candidat\ncandidat[«nom»]=«Ada»\nGOTOZAP Personne candidat\nGOTOPRINTDUTEXTE(«incorrect» )\nPAZ\nGOTOPRINTDUTEXTE(«ok» )\n";
using var failedTypeTestOutput=new StringWriter(CultureInfo.InvariantCulture);
new VirtualMachine(Compiler.Compile(failedTypeTestSource),failedTypeTestOutput).Run();
if(failedTypeTestOutput.ToString()!="ok")
{
    Console.Error.WriteLine($"GOTOZAP should skip a colony missing a required field: [{failedTypeTestOutput}]");return 1;
}
Console.WriteLine("PASS: GOTOZAP narrows colonies to troupeau types and skips incomplete colonies");

clrTypes.RegisterClrType<InteropContract>("InteropContract");
var clrTypeTestSource="InteropDerived! instance\nGOTOZAP InteropBase! instance\nGOTOPRINTDUTEXTE(«base» )\nPAZ\nGOTOZAP InteropContract! instance\nGOTOPRINTDUTEXTE(instance@Value)\nPAZ\n";
using var clrTypeTestOutput=new StringWriter(CultureInfo.InvariantCulture);
new VirtualMachine(Compiler.Compile(clrTypeTestSource,clrTypes),clrTypeTestOutput,modules:clrTypes).Run();
if(clrTypeTestOutput.ToString()!="base7")
{
    Console.Error.WriteLine($"GOTOZAP CLR base/interface test failed: [{clrTypeTestOutput}]");return 1;
}
var failedClrTypeTestSource="InteropDerived! instance\nGOTOZAP CompteurClr! instance\nGOTOPRINTDUTEXTE(«incorrect» )\nPAZ\nGOTOPRINTDUTEXTE(«ok» )\n";
using var failedClrTypeTestOutput=new StringWriter(CultureInfo.InvariantCulture);
new VirtualMachine(Compiler.Compile(failedClrTypeTestSource,clrTypes),failedClrTypeTestOutput,modules:clrTypes).Run();
if(failedClrTypeTestOutput.ToString()!="ok")
{
    Console.Error.WriteLine($"GOTOZAP should skip a value that does not match the CLR type: [{failedClrTypeTestOutput}]");return 1;
}
Console.WriteLine("PASS: GOTOZAP checks CLR inheritance and interfaces");
return 0;

sealed class Counter { public int Value { get; set; } }

public sealed class InteropCounter
{
    public InteropCounter(int value) => Value = value;
    public int Value { get; set; }
    public void Add(int amount) => Value += amount;
}

public struct InteropPoint
{
    public int X { get; set; }
}

public class InteropBase { }
public interface InteropContract { int Value { get; } }
public sealed class InteropDerived : InteropBase,InteropContract { public int Value=>7; }
