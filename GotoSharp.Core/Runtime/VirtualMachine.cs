using System.Globalization;
using System.Text;
using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace GotoPP;

public sealed class VirtualMachine
{
    private readonly CompiledProgram program;
    private readonly TextWriter writer;
    private readonly TextReader input;
    private readonly Action<bool> setCursorVisible;
    private readonly BuiltinFunctionRegistry builtins;
    private readonly GotoModuleRegistry modules;
    private readonly HashSet<string> loadedModules=new(StringComparer.Ordinal);
    private BuiltinCallContext? builtinContext;
    public VirtualMachine(CompiledProgram program,TextWriter? output=null,BuiltinFunctionRegistry? builtins=null,GotoModuleRegistry? modules=null,TextReader? input=null,TextWriter? error=null,IEnumerable<string>? arguments=null,Action<bool>? setCursorVisible=null)
    {
        this.program=program;writer=TextWriter.Synchronized(output??Console.Out);this.input=input??Console.In;this.setCursorVisible=setCursorVisible??SetConsoleCursorVisible;this.builtins=builtins??BuiltinFunctionRegistry.CreateDefault();this.modules=modules??new GotoModuleRegistry();globals=new(StringComparer.Ordinal);globals.TryAdd("TexteErreur","");globals.TryAdd("parametre",(arguments??[]).Select(value=>(object?)value).ToList());globals.TryAdd("entreestd",new GotoModuleInstance("fichier",new FileStreamHandle(this.input)));globals.TryAdd("sortiestd",new GotoModuleInstance("fichier",new FileStreamHandle(writer)));globals.TryAdd("erreurstd",new GotoModuleInstance("fichier",new FileStreamHandle(TextWriter.Synchronized(error??Console.Error))));globals.TryAdd("TOUCHEBAS",-80d);globals.TryAdd("TOUCHEHAUT",-72d);globals.TryAdd("TOUCHEGAUCHE",-75d);globals.TryAdd("TOUCHEDROITE",-77d);globals.TryAdd("TOUCHEECHAP",27d);staticRecords=new(StringComparer.Ordinal);loadedModules.Add(BuiltinModules.IoModuleName);loadedModules.Add(BuiltinModules.StandardModuleName);
    }
    private VirtualMachine(CompiledProgram program,TextWriter writer,TextReader input,Action<bool> setCursorVisible,BuiltinFunctionRegistry builtins,GotoModuleRegistry modules,ConcurrentDictionary<string,object?> globals,ConcurrentDictionary<string,RecordValue> staticRecords){this.program=program;this.writer=writer;this.input=input;this.setCursorVisible=setCursorVisible;this.builtins=builtins;this.modules=modules;this.globals=globals;this.staticRecords=staticRecords;loadedModules.Add(BuiltinModules.IoModuleName);loadedModules.Add(BuiltinModules.StandardModuleName);}
    private readonly object?[] stack=new object?[4096];
    private readonly List<object?> secondaryStack=[];
    private readonly ConcurrentDictionary<string,object?> globals;
    private readonly ConcurrentDictionary<string,RecordValue> staticRecords;
    private readonly Stack<(int ReturnAddress,Dictionary<string,object?>? Locals,int ParameterCount,RecordValue? This,int? ErrorHandler)> calls=[];
    private Dictionary<string,object?>? locals;
    private RecordValue? currentThis;
    private int parameterCount;
    private object? lastValue;
    private int? pendingGoto;
    public string Run()=>RunCore(0,null,0,null);
    private string RunCore(int entryPoint,Dictionary<string,object?>? initialLocals,int initialParameterCount,RecordValue? initialThis)
    {
        builtinContext=new BuiltinCallContext(writer,input,()=>lastValue,setCursorVisible,()=>calls.Count,target=>pendingGoto=target,ExecuteNestedSource,InsertArrayElement);
        locals=initialLocals;parameterCount=initialParameterCount;currentThis=initialThis;
        int sp=0,ip=entryPoint,steps=0;int? errorHandler=null; var instructions=program.Instructions;
        while(ip<instructions.Count)
        {
            if(++steps>1_000_000) throw new Exception("instruction limit exceeded");
            var ins=instructions[ip++];
            object? Pop()=>sp>0?stack[--sp]:throw new Exception("value stack underflow");
            void Push(object? value){if(sp==stack.Length)throw new Exception("value stack overflow");stack[sp++]=value;}
            void HandleGotoError()
            {
                sp=0;
                while(errorHandler is null&&calls.Count>0)
                {
                    var frame=calls.Pop();ip=frame.ReturnAddress;locals=frame.Locals;parameterCount=frame.ParameterCount;currentThis=frame.This;errorHandler=frame.ErrorHandler;
                }
                if(errorHandler is null)throw new Exception($"unhandled GOTO++ error: {Text(globals.GetValueOrDefault("TexteErreur"))}");
                ip=errorHandler.Value;
            }
            switch(ins.Op)
            {
                case OpCode.Constant: Push(ins.Operand is ResolvedMachineReference machine ? new ClrObjectInstance(typeof(MachineApingouin),new MachineApingouin(program,machine.Target)) : ins.Operand); break;
                case OpCode.Load: {var name=(string)ins.Operand!;if(locals is not null&&locals.TryGetValue(name,out var local))Push(local);else if(currentThis is not null&&currentThis.Fields.TryGetValue(name,out var member))Push(member);else Push(globals.GetValueOrDefault(name)??0d);break;}
                case OpCode.LoadType:{var typeName=(string)ins.Operand!;Push(typeName=="TuerOgre"?new BuiltinTypeValue(typeName):GetStaticRecord(typeName,0));break;}
                case OpCode.NewRecord:
                {
                    var typeName=(string)ins.Operand!;
                    if(typeName=="TuerOgre")Push(new RegexValue(""));
                    else if(modules.TryGetType(typeName,out var moduleType))
                    {
                        EnsureModuleLoaded(moduleType.ModuleName);
                        Push(new GotoModuleInstance(typeName,moduleType.Constructor(ModuleContext(),Array.Empty<object?>())??throw new Exception($"constructor for module type {typeName} returned null")));
                    }
                    else Push(CreateRecord(typeName,0));
                    break;
                }
                case OpCode.NewAnonymousTroupeau:
                {
                    var names=(IReadOnlyList<string>)ins.Operand!;
                    var record=new RecordValue("$anonymous") { AnonymousFieldNames=names };
                    foreach(var name in names)record.Fields[name]=0d;
                    Push(record);break;
                }
                case OpCode.NewClrObject:
                {
                    var site=(ClrObjectCreationSite)ins.Operand!;var args=new object?[site.ArgumentCount];for(int i=args.Length-1;i>=0;i--)args[i]=Pop();
                    if(!modules.TryGetClrType(site.TypeName,out var clrType))throw new Exception($"unknown CLR type {site.TypeName}");
                    Push(CreateClrObject(clrType,args));break;
                }
                case OpCode.NewTypedArray:{var info=(TypedArrayInfo)ins.Operand!;Push(new TypedArrayValue(info.TypeName,info.ArrayDepth));break;}
                case OpCode.ZapRecord:
                {
                    var zap=(ZapInfo)ins.Operand!;object? source=locals is not null&&locals.TryGetValue(zap.VariableName,out var local)?local:currentThis is not null&&currentThis.Fields.TryGetValue(zap.VariableName,out var member)?member:globals.GetValueOrDefault(zap.VariableName);
                    source=Dereference(source);var converted=CreateRecord(zap.TypeName,0);
                    if(!program.RecordTypes.TryGetValue(zap.TypeName,out var targetInfo))throw new Exception($"unknown troupeau type {zap.TypeName}");
                    for(int i=0;i<targetInfo.Fields.Count;i++)
                    {
                        object? value=source switch{List<object?> array when i<array.Count=>array[i],RecordValue record when program.RecordTypes.TryGetValue(record.TypeName,out var sourceInfo)&&i<sourceInfo.Fields.Count=>GetFieldRecord(record,sourceInfo.Fields[i].Name).Fields.GetValueOrDefault(sourceInfo.Fields[i].Name),_=>null};
                        if(value is not null){var field=targetInfo.Fields[i];var owner=GetFieldRecord(converted,field.Name);owner.Fields[field.Name]=value;}
                    }
                    if(locals is not null&&locals.ContainsKey(zap.VariableName))locals[zap.VariableName]=converted;else if(currentThis is not null&&currentThis.Fields.ContainsKey(zap.VariableName))currentThis.Fields[zap.VariableName]=converted;else if(locals is not null)locals[zap.VariableName]=converted;else globals[zap.VariableName]=converted;
                    break;
                }
                case OpCode.IsType:
                {
                    var test=(TypeTestInfo)ins.Operand!;var value=Dereference(Pop());bool matches=false;
                    if(test.IsClrType)
                    {
                        if(modules.TryGetClrType(test.TypeName,out var clrType))
                        {
                            object? candidate=value is ClrObjectInstance clr?clr.Instance:value;
                            matches=candidate is not null&&clrType.IsInstanceOfType(candidate);
                        }
                    }
                    else if(program.RecordTypes.TryGetValue(test.TypeName,out var recordType))
                    {
                        IReadOnlyDictionary<string,object?>? fields=value switch
                        {
                            RecordValue record=>record.Fields,
                            ClrObjectInstance{Instance:Colonie colony}=>colony,
                            Colonie colony=>colony,
                            Dictionary<string,object?> dictionary=>dictionary,
                            _=>null
                        };
                        matches=fields is not null&&recordType.Fields.All(field=>fields.ContainsKey(field.Name));
                    }
                    Push(matches?1d:0d);break;
                }
                case OpCode.LoadModule:LoadModule((string)ins.Operand!);break;
                case OpCode.Duplicate:if(sp==0)throw new Exception("value stack underflow");Push(stack[sp-1]);break;
                case OpCode.SecondaryPush:secondaryStack.Add(Pop());break;
                case OpCode.SecondaryPushAll:while(sp>0)secondaryStack.Add(Pop());break;
                case OpCode.SecondaryPop:if(secondaryStack.Count==0)throw new Exception("secondary value stack underflow");Push(secondaryStack[^1]);secondaryStack.RemoveAt(secondaryStack.Count-1);break;
                case OpCode.SecondaryPopAll:if(secondaryStack.Count==0)throw new Exception("secondary value stack underflow");while(secondaryStack.Count>0){Push(secondaryStack[^1]);secondaryStack.RemoveAt(secondaryStack.Count-1);}break;
                case OpCode.SecondaryPeek:if(secondaryStack.Count==0)throw new Exception("secondary value stack underflow");Push(secondaryStack[^1]);break;
                case OpCode.SecondaryPeekAll:if(secondaryStack.Count==0)throw new Exception("secondary value stack underflow");foreach(var value in secondaryStack)Push(value);break;
                case OpCode.SetErrorHandler:errorHandler=(int)ins.Operand!;break;
                case OpCode.RandomJump:
                {
                    var jump=(ResolvedRandomJumpSite)ins.Operand!;var probabilities=new double[jump.Targets.Count];var dynamicTargets=new object?[jump.Targets.Count];
                    for(int i=probabilities.Length-1;i>=0;i--){probabilities[i]=Math.Max(0,Num(Pop()));if(jump.Targets[i] is null)dynamicTargets[i]=Pop();}
                    double chance=Random.Shared.NextDouble();bool selected=false;
                    for(int i=jump.Targets.Count-1;i>=0;i--)
                    {
                        double probability=probabilities[i];
                        if(chance<probability)
                        {
                            selected=true;if(jump.Returnable){calls.Push((ip,locals,parameterCount,currentThis,errorHandler));errorHandler=null;}
                            if(jump.Targets[i] is int staticTarget)ip=staticTarget;
                            else
                            {
                                string dynamicLabel=Convert.ToInt64(Num(dynamicTargets[i]),CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
                                if(!program.LabelTargets.TryGetValue(dynamicLabel,out int dynamicAddress))throw new Exception($"random-jump target {dynamicLabel} is undefined");
                                ip=dynamicAddress;
                            }
                            break;
                        }
                        chance-=probability;
                    }
                    if(!selected&&jump.Returnable)Push(0d);
                    break;
                }
                case OpCode.SpawnTask:
                {
                    int target=(int)ins.Operand!;var childLocals=locals is null?null:new Dictionary<string,object?>(locals,StringComparer.Ordinal);int childParameterCount=parameterCount;var childThis=currentThis;var child=new VirtualMachine(program,writer,input,setCursorVisible,builtins,modules,globals,staticRecords);child.loadedModules.UnionWith(loadedModules);var task=Task.Run(()=>child.RunCore(target,childLocals,childParameterCount,childThis));Push(new ParallelTaskValue(task));break;
                }
                case OpCode.IsReferenceValid:{var reference=AsBebePingouin(Pop())??throw new Exception("estrefvalide requires a reference");Push(reference.IsValid?1d:0d);break;}
                case OpCode.Exists:{var value=Pop();Push(AsBebePingouin(value) is BebePingouin reference?reference.IsValid?1d:0d:value is not null?1d:0d);break;}
                case OpCode.LoadMember:{var target=GetMemberTarget(Pop());var name=(string)ins.Operand!;if(target is ClrObjectInstance clr)Push(ReadClrMember(clr,name));else{var receiver=target as RecordValue??throw new Exception("member access requires a declared troupeau or CLR value");var record=GetFieldRecord(receiver,name);Push(record.Fields.GetValueOrDefault(name)??0d);}break;}
                case OpCode.LoadThis:Push(currentThis??throw new Exception("monpitipingouin used outside a machine method"));break;
                case OpCode.ReferenceVariable:Push(CreateVariableReference((string)ins.Operand!));break;
                case OpCode.ReferenceMember:{var target=GetMemberTarget(Pop());var name=(string)ins.Operand!;if(target is ClrObjectInstance{Instance:Colonie colony}&&colony.ContainsKey(name))Push(CreateColonieReference(colony,name));else if(target is ClrObjectInstance clr)Push(new BebePingouin(()=>ReadClrMember(clr,name),value=>WriteClrMember(clr,name,value),$"CLR member {name}"));else{var receiver=target as RecordValue??throw new Exception("member reference requires a declared troupeau or CLR value");var record=GetFieldRecord(receiver,name);Push(CreateMemberReference(record,name));}break;}
                case OpCode.ReferenceIndex:{var key=Dereference(Pop());var target=Dereference(Pop());Push(CreateIndexReference(target,key));break;}
                case OpCode.Dereference:{var reference=AsBebePingouin(Pop())??throw new Exception("# requires a reference");Push(reference.Read());break;}
                case OpCode.ReferenceKey:{var value=AsBebePingouin(Pop());if(value is not BebePingouin{Key:string key})throw new Exception("\" requires a reference to a hash table entry");Push(key);break;}
                case OpCode.NewBaby:{var cell=new object?[]{0d};Push(new BebePingouin(()=>cell[0],value=>cell[0]=value,"baby penguin"));break;}
                case OpCode.LoadIndex:{var key=Dereference(Pop());var target=Dereference(Pop());Push(ReadIndex(target,key));break;}
                case OpCode.ParameterCount:Push((double)parameterCount);break;
                case OpCode.Length:{var value=Dereference(Pop());Push(value switch{List<object?> list=>(double)list.Count,Dictionary<string,object?> table=>(double)table.Count,ClrObjectInstance{Instance:Colonie table}=>(double)table.Count,string text=>(double)text.Length,_=>0d});break;}
                case OpCode.ToInteger:Push(ToInteger(Pop()));break;
                case OpCode.ToNumber:Push(Num(Pop()));break;
                case OpCode.ToChance:Push(new ChanceValue(Num(Pop())));break;
                case OpCode.ToCharacter:Push(new CharacterValue((char)Convert.ToInt32(ToInteger(Pop()),CultureInfo.InvariantCulture)));break;
                case OpCode.LastValue: Push(lastValue); break;
                case OpCode.Store: {var name=(string)ins.Operand!;var value=Pop();StoreVariable(name,value);lastValue=CreateVariableReference(name);break;}
                case OpCode.StoreLocal: {var name=(string)ins.Operand!;var value=Pop();if(locals is null)throw new Exception("local store used outside an ASV function");locals[name]=PreserveDeclaredArray(locals.GetValueOrDefault(name),value);lastValue=CreateVariableReference(name);break;}
                case OpCode.StoreClr:{var site=(ClrVariableStoreSite)ins.Operand!;StoreClrVariable(site,Pop());lastValue=CreateVariableReference(site.Name);break;}
                case OpCode.StoreReference:{var target=AsBebePingouin(Pop())??throw new Exception("reference assignment requires a reference");var value=Pop();object? previous=target.Read();target.Write(PreserveDeclaredArray(previous,value));lastValue=target;break;}
                case OpCode.StoreIndex:{var key=Dereference(Pop());var target=Dereference(Pop());var value=Pop();if(target is ClrObjectInstance{Instance:Colonie colony}){if(key is not string colonyKey)throw new Exception("colonie keys must be strings");colony[colonyKey]=value;lastValue=CreateColonieReference(colony,colonyKey);}else if(target is Dictionary<string,object?> table){if(key is not string text)throw new Exception("hash table keys must be strings");table[text]=value;lastValue=CreateIndexReference(table,text);}else if(target is List<object?> array){int index=Convert.ToInt32(key,CultureInfo.InvariantCulture);if(index<0)throw new Exception("array index cannot be negative");EnsureArrayIndex(array,index);array[index]=array is TypedArrayValue typed?ConvertTypedItem(typed,value):value;lastValue=CreateIndexReference(array,index);}else if(target is RecordValue record&&program.RecordTypes.TryGetValue(record.TypeName,out var recordInfo)){int memberIndex=Convert.ToInt32(key,CultureInfo.InvariantCulture);if((uint)memberIndex>=(uint)recordInfo.Fields.Count)throw new Exception($"property index {memberIndex} is outside troupeau {record.TypeName}");var field=recordInfo.Fields[memberIndex];var owner=GetFieldRecord(record,field.Name);owner.Fields[field.Name]=ConvertRecordFieldValue(owner,field.Name,value);lastValue=CreateMemberReference(owner,field.Name);}else if(target is RecordValue anonymous&&anonymous.TypeName=="$anonymous"){int memberIndex=Convert.ToInt32(key,CultureInfo.InvariantCulture);if((uint)memberIndex>=(uint)anonymous.AnonymousFieldNames.Count)throw new Exception("property index is outside anonymous troupeau");var name=anonymous.AnonymousFieldNames[memberIndex];anonymous.Fields[name]=value;lastValue=CreateMemberReference(anonymous,name);}else if(target is double&&ins.Operand is string variableName){if(key is string hashKey){var created=new Dictionary<string,object?>(StringComparer.Ordinal){{hashKey,value}};StoreVariable(variableName,created);lastValue=CreateIndexReference(created,hashKey);}else{int index=Convert.ToInt32(key,CultureInfo.InvariantCulture);if(index<0)throw new Exception("array index cannot be negative");var created=new List<object?>();EnsureArrayIndex(created,index);created[index]=value;StoreVariable(variableName,created);lastValue=CreateIndexReference(created,index);}}else throw new Exception("indexed assignment requires an array, hash table, or troupeau property");break;}
                case OpCode.StoreMember:{var target=GetMemberTarget(Pop());var value=Pop();var name=(string)ins.Operand!;if(target is ClrObjectInstance{Instance:Colonie colony} colonyObject&&!HasClrMember(colonyObject,name)){colony[name]=value;lastValue=CreateColonieReference(colony,name);}else if(target is ClrObjectInstance clr){WriteClrMember(clr,name,value);lastValue=new BebePingouin(()=>ReadClrMember(clr,name),updated=>WriteClrMember(clr,name,updated),$"CLR member {name}");}else{var receiver=target as RecordValue??throw new Exception("member assignment requires a declared troupeau or CLR value");var record=GetFieldRecord(receiver,name);record.Fields[name]=ConvertRecordFieldValue(record,name,value);lastValue=CreateMemberReference(record,name);}break;}
                case OpCode.Add: {var b=Pop();var a=Pop();Push(a is string||b is string?Text(a)+Text(b):Num(a)+Num(b));break;}
                case OpCode.SuperPlus:{var b=Convert.ToInt32(Pop(),CultureInfo.InvariantCulture);var original=Pop();if(AsBebePingouin(original) is BebePingouin{CanAdvance:true} reference)Push(reference.Advance(b));else{var a=Dereference(original);Push(a is CharacterValue ch?new CharacterValue((char)(ch.Value+b)):Num(a)+b);}break;}
                case OpCode.Subtract:{var b=Num(Pop());var a=Num(Pop());Push(a-b);break;}
                case OpCode.Multiply:{var b=Num(Pop());var a=Num(Pop());Push(a*b);break;}
                case OpCode.Divide:{var b=Num(Pop());var a=Num(Pop());Push(a/b);break;}
                case OpCode.Modulo:{var b=Num(Pop());var a=Num(Pop());Push(a%b);break;}
                case OpCode.Negate:Push(-Num(Pop()));break;
                case OpCode.Compare:{var right=Num(Pop());var left=Num(Pop());var result=(string)ins.Operand! switch {"inf"=>left<right,"sup"=>left>right,"diff"=>left!=right,"eg"=>left==right,"infeg"=>left<=right,"supeg"=>left>=right,_=>false};Push(result?1d:0d);break;}
                case OpCode.BitwiseAnd:{var b=(int)Num(Pop());var a=(int)Num(Pop());Push(a&b);break;}
                case OpCode.BitwiseOr:{var b=(int)Num(Pop());var a=(int)Num(Pop());Push(a|b);break;}
                case OpCode.ShiftLeft:{var b=(int)Num(Pop());var a=(int)Num(Pop());Push(a<<b);break;}
                case OpCode.ShiftRight:{var b=(int)Num(Pop());var a=(int)Num(Pop());Push(a>>b);break;}
                case OpCode.LogicalNot:Push(Truthy(Pop())?0d:1d);break;
                case OpCode.LogicalAnd:{var right=Pop();var left=Pop();Push(Truthy(left)&&Truthy(right)?1d:0d);break;}
                case OpCode.LogicalOr:{var right=Pop();var left=Pop();Push(Truthy(left)||Truthy(right)?1d:0d);break;}
                case OpCode.ToBoolean:Push(Truthy(Pop())?1d:0d);break;
                case OpCode.Concat:{var right=Text(Pop());var left=Text(Pop());Push(right+left);break;}
                case OpCode.Call:{var call=(CallSite)ins.Operand!; var args=new object?[call.ArgumentCount];for(int i=0;i<args.Length;i++)args[i]=Pop();if(call.Name=="GOTOerreur"){if(args.Length>1)throw new Exception("GOTOerreur accepts zero or one argument");if(args.Length==1)globals["TexteErreur"]=args[0];HandleGotoError();break;}if(builtins.TryInvoke(call.Name,builtinContext!,args,out var value)||TryInvokeModuleFunction(call.Name,args,out value)){if(pendingGoto is int target){pendingGoto=null;ip=target;}else Push(value);break;}throw new Exception($"unknown function {call.Name}");}
                case OpCode.CallUser:{var call=(ResolvedUserCall)ins.Operand!;var args=new object?[call.ArgumentCount];for(int i=args.Length-1;i>=0;i--)args[i]=Pop();if(!program.Functions.TryGetValue(call.Target,out var function))throw new Exception("label is not a callable ASV function");if(function.ThisType is not null)throw new Exception($"{function.Name} is a machine method and needs an instance receiver");if(args.Length!=function.Parameters.Count)throw new Exception($"function {function.Name} expects {function.Parameters.Count} argument(s), got {args.Length}");calls.Push((ip,locals,parameterCount,currentThis,errorHandler));locals=function.Parameters.Select((name,i)=>(Name:name,Value:args[i])).ToDictionary(x=>x.Name,x=>x.Value,StringComparer.Ordinal);parameterCount=args.Length;currentThis=null;errorHandler=null;ip=call.Target;break;}
                case OpCode.CallMethod:
                {
                    var call=(MethodCallSite)ins.Operand!;var args=new object?[call.ArgumentCount];for(int i=args.Length-1;i>=0;i--)args[i]=Pop();var targetObject=GetMemberTarget(Pop());
                    if(targetObject is BuiltinTypeValue{ Name:"TuerOgre" })
                    {
                        if(call.Name=="Compiler"&&args.Length==1){Push(new RegexValue(Convert.ToString(Dereference(args[0]),CultureInfo.InvariantCulture)??""));break;}
                        if((call.Name is "Valeur" or "DerValeur")&&args.Length==1)
                        {
                            int group=Convert.ToInt32(Num(args[0]),CultureInfo.InvariantCulture);var match=builtinContext?.LastRegexMatch;
                            Push(match is not null&&group>=0&&group<match.Groups.Count?match.Groups[group].Value:"");break;
                        }
                        throw new Exception($"unknown TuerOgre method {call.Name}");
                    }
                    if(targetObject is GotoModuleInstance moduleInstance)
                    {
                        if(!modules.TryGetType(moduleInstance.TypeName,out var moduleType))throw new Exception($"unknown module type {moduleInstance.TypeName}");
                        EnsureModuleLoaded(moduleType.ModuleName);
                        if(!moduleType.Methods.TryGetValue(call.Name,out var method))throw new Exception($"unknown module method {call.Name} on {moduleInstance.TypeName}");
                        Push(method(ModuleContext(),moduleInstance.Instance,args));break;
                    }
                    if(targetObject is ClrObjectInstance clrInstance){Push(InvokeClrMethod(clrInstance,call.Name,args));break;}
                    var receiver=targetObject as RecordValue??throw new Exception("machine call requires a troupeau instance");
                    int target;
                    if(!(call.IdentityKey is not null&&receiver.Methods.TryGetValue(call.IdentityKey,out target))&&!receiver.Methods.TryGetValue(call.Name,out target))
                    {
                        if(!receiver.Fields.TryGetValue(call.Name,out var callable)||Dereference(callable) is not (double or int or long or ClrObjectInstance{Instance:MachineApingouin}))
                            throw new Exception($"unknown machine method {call.Name} on {receiver.TypeName}");
                        var machineTarget=Dereference(callable);
                        target=machineTarget is ClrObjectInstance{Instance:MachineApingouin machineValue}?machineValue.EntryPoint:Convert.ToInt32(machineTarget,CultureInfo.InvariantCulture);
                    }
                    if(!program.Functions.TryGetValue(target,out var function)||function.ThisType is null)throw new Exception($"{call.Name} is not defined as a machine method");
                    if(args.Length!=function.Parameters.Count)throw new Exception($"machine method {call.Name} expects {function.Parameters.Count} argument(s), got {args.Length}");
                    calls.Push((ip,locals,parameterCount,currentThis,errorHandler));locals=function.Parameters.Select((name,i)=>(Name:name,Value:args[i])).ToDictionary(x=>x.Name,x=>x.Value,StringComparer.Ordinal);parameterCount=args.Length;currentThis=function.IsGivre&&function.ThisType is not null?GetStaticRecord(function.ThisType,0):receiver;errorHandler=null;ip=target;break;
                }
                case OpCode.Return:{var value=Pop();if(calls.Count==0)throw new Exception("REGOTO without an active function call");var frame=calls.Pop();ip=frame.ReturnAddress;locals=frame.Locals;parameterCount=frame.ParameterCount;currentThis=frame.This;errorHandler=frame.ErrorHandler;Push(value);break;}
                case OpCode.Jump:ip=(int)ins.Operand!;break;
                case OpCode.JumpIfFalse:if(!Truthy(Pop()))ip=(int)ins.Operand!;break;
                case OpCode.SkipByChance:{var chance=(ResolvedChanceSkip)ins.Operand!;if(Random.Shared.Next(100)<chance.Percent)ip=chance.Target;break;}
                case OpCode.LabelMark:break;
                case OpCode.FunctionMetadata:break;
                case OpCode.TypeMetadata:break;
                case OpCode.Pop:Pop();break;
                case OpCode.Stop:return "";
                case OpCode.FinishTask:return "";
                default:throw new Exception($"unsupported instruction {ins.Op}");
            }
        }
        return "";
    }
    private static ClrObjectInstance CreateClrObject(Type type,IReadOnlyList<object?> args)
    {
        if(args.Count==0&&type==typeof(string))return new ClrObjectInstance(type,string.Empty);
        if(args.Count==0&&type==typeof(object))return new ClrObjectInstance(type,new object());
        if(args.Count==1&&(type.IsPrimitive||type==typeof(string)||type==typeof(decimal)))
        {
            if(TryConvertClrValue(args[0],type,out var scalar,out _))return new ClrObjectInstance(type,scalar!);
            throw new Exception($"cannot convert constructor argument to CLR type {type.Name}");
        }
        foreach(var constructor in type.GetConstructors(System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Instance).Where(candidate=>candidate.GetParameters().Length==args.Count))
            if(TryPrepareClrArguments(constructor.GetParameters(),args,out var converted,out _))
                try{return new ClrObjectInstance(type,constructor.Invoke(converted));}catch(System.Reflection.TargetInvocationException error){throw new Exception($"CLR constructor {type.Name} failed: {error.InnerException?.Message??error.Message}");}
        if(args.Count==0&&type.IsValueType)return new ClrObjectInstance(type,Activator.CreateInstance(type)!);
        throw new Exception($"no compatible public constructor for CLR type {type.Name} with {args.Count} argument(s)");
    }
    private static object? InvokeClrMethod(ClrObjectInstance target,string name,IReadOnlyList<object?> args)
    {
        var candidates=target.Type.GetMethods(System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Instance)
            .Where(method=>method.Name==name&&!method.IsSpecialName&&!method.ContainsGenericParameters&&method.GetParameters().Length==args.Count)
            .Select(method=>{bool compatible=TryPrepareClrArguments(method.GetParameters(),args,out var converted,out int score);return(Method:method,Compatible:compatible,Arguments:converted,Score:score);})
            .Where(candidate=>candidate.Compatible).OrderBy(candidate=>candidate.Score).ToArray();
        if(candidates.Length==0)throw new Exception($"no compatible CLR method {target.Type.Name}@{name} with {args.Count} argument(s)");
        try
        {
            var selected=candidates[0];var result=selected.Method.Invoke(target.Instance,selected.Arguments);
            return selected.Method.ReturnType==typeof(void)?0d:WrapClrResult(result);
        }
        catch(System.Reflection.TargetInvocationException error){throw new Exception($"CLR method {target.Type.Name}@{name} failed: {error.InnerException?.Message??error.Message}");}
    }
    private static object? ReadClrMember(ClrObjectInstance target,string name)
    {
        if(target.Instance is Colonie colony&&colony.TryGetValue(name,out var dynamicValue))return dynamicValue;
        var property=target.Type.GetProperty(name,System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Instance);
        if(property is not null&&property.GetIndexParameters().Length==0&&property.GetMethod is not null)return WrapClrResult(property.GetValue(target.Instance));
        var field=target.Type.GetField(name,System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Instance);
        if(field is not null)return WrapClrResult(field.GetValue(target.Instance));
        throw new Exception($"CLR type {target.Type.Name} has no readable property or field {name}");
    }
    private static bool HasClrMember(ClrObjectInstance target,string name)
        =>target.Type.GetProperty(name,System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Instance) is not null||target.Type.GetField(name,System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Instance) is not null;
    private static void WriteClrMember(ClrObjectInstance target,string name,object? value)
    {
        var property=target.Type.GetProperty(name,System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Instance);
        if(property is not null&&property.GetIndexParameters().Length==0&&property.SetMethod is not null)
        {
            if(!TryConvertClrValue(value,property.PropertyType,out var converted,out _))throw new Exception($"cannot assign {Text(value)} to CLR property {name} of type {property.PropertyType.Name}");
            property.SetValue(target.Instance,converted);return;
        }
        var field=target.Type.GetField(name,System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Instance);
        if(field is not null&&!field.IsInitOnly&&!field.IsLiteral)
        {
            if(!TryConvertClrValue(value,field.FieldType,out var converted,out _))throw new Exception($"cannot assign {Text(value)} to CLR field {name} of type {field.FieldType.Name}");
            field.SetValue(target.Instance,converted);return;
        }
        throw new Exception($"CLR type {target.Type.Name} has no writable property or field {name}");
    }
    private static object? WrapClrResult(object? value)
    {
        if(value is null)return null;
        var type=value.GetType();
        if(type==typeof(string)||type==typeof(char)||type.IsPrimitive||type.IsEnum||type==typeof(decimal))return value is char character?new CharacterValue(character):value;
        return new ClrObjectInstance(type,value);
    }
    private static bool TryPrepareClrArguments(System.Reflection.ParameterInfo[] parameters,IReadOnlyList<object?> args,out object?[] converted,out int score)
    {
        converted=new object?[args.Count];score=0;
        if(parameters.Length!=args.Count)return false;
        for(int i=0;i<parameters.Length;i++)
        {
            if(!TryConvertClrValue(args[i],parameters[i].ParameterType,out converted[i],out int itemScore))return false;
            score+=itemScore;
        }
        return true;
    }
    private static bool TryConvertClrValue(object? value,Type targetType,out object? converted,out int score)
    {
        if(targetType==typeof(BebePingouin))
        {
            var baby=value switch{BebePingouin reference=>reference,ClrObjectInstance{Instance:BebePingouin reference}=>reference,_=>null};
            if(baby is not null){converted=baby;score=0;return true;}
        }
        value=Dereference(value);
        if(value is ClrObjectInstance clrValue)value=clrValue.Instance;
        var nullable=Nullable.GetUnderlyingType(targetType);if(nullable is not null)targetType=nullable;
        if(value is null){converted=null;score=targetType.IsValueType?int.MaxValue:0;return !targetType.IsValueType;}
        if(targetType==value.GetType()){converted=value;score=0;return true;}
        if(targetType.IsInstanceOfType(value)){converted=value;score=1;return true;}
        if(value is CharacterValue character)
        {
            value=character.Value;
            if(targetType==typeof(char)){converted=value;score=0;return true;}
        }
        try
        {
            if(targetType.IsEnum){converted=Enum.ToObject(targetType,Convert.ToInt64(value,CultureInfo.InvariantCulture));score=2;return true;}
            if(targetType==typeof(string)){converted=Text(value);score=3;return true;}
            converted=Convert.ChangeType(value,targetType,CultureInfo.InvariantCulture);score=targetType==typeof(double)&&value is double?0:1;return true;
        }
        catch(InvalidCastException){converted=null;score=0;return false;}
        catch(FormatException){converted=null;score=0;return false;}
        catch(OverflowException){converted=null;score=0;return false;}
    }
    private GotoModuleCallContext ModuleContext()=>new(writer);
    private void ExecuteNestedSource(string source)
    {
        var nestedProgram=Compiler.Compile(source,modules);
        var nested=new VirtualMachine(nestedProgram,writer,input,setCursorVisible,builtins,modules,globals,staticRecords);
        nested.loadedModules.UnionWith(loadedModules);
        nested.RunCore(0,null,0,null);
    }
    private void LoadModule(string name)
    {
        if(!modules.TryGetModule(name,out _))throw new Exception($"module {name} is not registered");
        loadedModules.Add(name);
    }
    private void EnsureModuleLoaded(string name)
    {
        if(!loadedModules.Contains(name))throw new Exception($"module {name} must be loaded with GOTOMODULE first");
    }
    private bool TryInvokeModuleFunction(string name,IReadOnlyList<object?> args,out object? value)
    {
        foreach(var moduleName in loadedModules)
            if(modules.TryInvokeFunction(moduleName,name,ModuleContext(),args,out value))return true;
        value=null;return false;
    }
    private RecordValue GetStaticRecord(string typeName,int depth)
    {
        if(depth>64)throw new Exception($"recursive troupeau initialization for {typeName}");
        lock(staticRecords)
        {
            if(staticRecords.TryGetValue(typeName,out var existing))return existing;
            if(!program.RecordTypes.TryGetValue(typeName,out var info))throw new Exception($"unknown troupeau type {typeName}");
            var type=new RecordValue(typeName,true);staticRecords[typeName]=type;
            foreach(var field in info.Fields)
                if(info.IsGivre||field.IsGivre)type.Fields[field.Name]=CreateFieldValue(field,depth+1);
            foreach(var method in info.Methods)
                if(info.IsGivre||method.IsGivre)
                    if(program.LabelTargets.TryGetValue(method.LabelName??method.Name,out int target)){type.Methods[method.IdentityKey??method.Name]=target;type.Methods[method.Name]=target;}
            if(info.IsGivre&&info.ConstructorName is not null)
                if(program.LabelTargets.TryGetValue(info.ConstructorName,out int constructor))type.Methods["__constructor"]=constructor;
            return type;
        }
    }
    private RecordValue GetFieldRecord(RecordValue receiver,string name)
    {
        if(receiver.IsTypeProxy)return receiver;
        if(program.RecordTypes.TryGetValue(receiver.TypeName,out var info)&&(info.IsGivre||info.Fields.Any(field=>field.Name==name&&field.IsGivre)))return GetStaticRecord(receiver.TypeName,0);
        return receiver;
    }
    private object? CreateFieldValue(RecordFieldInfo field,int depth)
    {
        if(field.ArrayDepth>0)return new TypedArrayValue(field.TypeName,field.ArrayDepth);
        if(field.IsClrType)
        {
            if(!modules.TryGetClrType(field.TypeName!,out var clrType))throw new Exception($"unknown CLR type {field.TypeName}");
            return CreateClrObject(clrType,Array.Empty<object?>());
        }
        return field.TypeName is null?0d:CreateRecord(field.TypeName,depth);
    }
    private BebePingouin CreateVariableReference(string name)
    {
        var frame=locals;
        if(frame is not null&&frame.ContainsKey(name))
            return new BebePingouin(()=>frame.GetValueOrDefault(name)??0d,value=>frame[name]=value,$"variable {name}");
        if(currentThis is not null&&currentThis.Fields.ContainsKey(name))return CreateMemberReference(currentThis,name);
        if(globals.ContainsKey(name))return new BebePingouin(()=>globals.GetValueOrDefault(name)??0d,value=>globals[name]=value,$"global {name}");
        if(frame is not null)return new BebePingouin(()=>frame.GetValueOrDefault(name)??0d,value=>frame[name]=value,$"variable {name}");
        return new BebePingouin(()=>globals.GetValueOrDefault(name)??0d,value=>globals[name]=value,$"global {name}");
    }
    private void StoreVariable(string name,object? value)
    {
        if(locals is not null&&locals.ContainsKey(name)){locals[name]=PreserveDeclaredArray(locals[name],value);return;}
        if(currentThis is not null&&currentThis.Fields.ContainsKey(name)){currentThis.Fields[name]=PreserveDeclaredArray(currentThis.Fields[name],value);return;}
        if(globals.ContainsKey(name)){globals[name]=PreserveDeclaredArray(globals[name],value);return;}
        if(locals is not null){locals[name]=value;return;}
        globals[name]=value;
    }
    private void StoreClrVariable(ClrVariableStoreSite site,object? value)
    {
        if(!modules.TryGetClrType(site.TypeName,out var type))throw new Exception($"unknown CLR type {site.TypeName}");
        if(!TryConvertClrValue(value,type,out var converted,out _))throw new Exception($"cannot assign {Text(value)} to CLR variable {site.Name} of type {type.Name}");
        object? stored=converted is null?null:new ClrObjectInstance(type,converted);
        if(site.IsLocal)
        {
            if(locals is null)throw new Exception("local CLR store used outside an ASV function");
            locals[site.Name]=stored;
        }
        else StoreVariable(site.Name,stored);
    }
    private BebePingouin CreateMemberReference(RecordValue record,string name)=>new(()=>record.Fields.GetValueOrDefault(name)??0d,value=>record.Fields[name]=ConvertRecordFieldValue(record,name,value),$"member {name}");
    private object? ConvertRecordFieldValue(RecordValue record,string name,object? value)
    {
        if(program.RecordTypes.TryGetValue(record.TypeName,out var info)&&info.Fields.FirstOrDefault(field=>field.Name==name) is {IsClrType:true,TypeName:string typeName})
        {
            if(!modules.TryGetClrType(typeName,out var type))throw new Exception($"unknown CLR type {typeName}");
            if(!TryConvertClrValue(value,type,out var converted,out _))throw new Exception($"cannot assign {Text(value)} to CLR field {name} of type {type.Name}");
            return converted is null?null:new ClrObjectInstance(type,converted);
        }
        return value;
    }
    private object? ReadIndex(object? target,object? key)
    {
        if(target is RecordValue record&&program.RecordTypes.TryGetValue(record.TypeName,out var recordInfo))
        {
            int memberIndex=Convert.ToInt32(key,CultureInfo.InvariantCulture);
            if((uint)memberIndex>=(uint)recordInfo.Fields.Count)throw new Exception($"property index {memberIndex} is outside troupeau {record.TypeName}");
            var field=recordInfo.Fields[memberIndex];var owner=GetFieldRecord(record,field.Name);return owner.Fields.GetValueOrDefault(field.Name)??0d;
        }
        if(target is RecordValue anonymous&&anonymous.TypeName=="$anonymous")
        {
            int memberIndex=Convert.ToInt32(key,CultureInfo.InvariantCulture);
            return (uint)memberIndex<(uint)anonymous.AnonymousFieldNames.Count?anonymous.Fields.GetValueOrDefault(anonymous.AnonymousFieldNames[memberIndex])??0d:0d;
        }
        if(target is List<object?> array)
        {
            int index=Convert.ToInt32(key,CultureInfo.InvariantCulture);
            if(index<0)throw new Exception("array index cannot be negative");
            if(array is TypedArrayValue)EnsureArrayIndex(array,index);
            return index<array.Count?array[index]:0d;
        }
        if(target is ClrObjectInstance{Instance:Colonie colony}&&key is string colonyKey)return colony.GetValueOrDefault(colonyKey)??0d;
        if(target is Dictionary<string,object?> table&&key is string text)return table.GetValueOrDefault(text)??0d;
        return 0d;
    }
    private object? PreserveDeclaredArray(object? previous,object? value)
    {
        if(previous is not TypedArrayValue typed)return value;
        if(value is double number&&number==0d)return new TypedArrayValue(typed.TypeName,typed.ArrayDepth);
        if(value is not List<object?> values)return value;
        var result=new TypedArrayValue(typed.TypeName,typed.ArrayDepth);
        foreach(var item in values)result.Add(ConvertTypedItem(typed,item));
        return result;
    }
    private object? ConvertTypedItem(TypedArrayValue array,object? value)
    {
        value=Dereference(value);
        if(array.ArrayDepth>1)
        {
            if(value is not List<object?> nested)return value;
            var result=new TypedArrayValue(array.TypeName,array.ArrayDepth-1);
            foreach(var item in nested)result.Add(ConvertTypedItem(new TypedArrayValue(array.TypeName,array.ArrayDepth-1),item));
            return result;
        }
        if(array.TypeName is null||value is not List<object?> fields||!program.RecordTypes.TryGetValue(array.TypeName,out var type))return value;
        var record=CreateRecord(array.TypeName,0);
        for(int i=0;i<Math.Min(fields.Count,type.Fields.Count);i++)
        {
            var field=type.Fields[i];var owner=GetFieldRecord(record,field.Name);owner.Fields[field.Name]=Dereference(fields[i]);
        }
        return record;
    }
    private void InsertArrayElement(object? target,object? value,bool atBeginning)
    {
        if(target is not BebePingouin reference)throw new Exception("passez une référence");
        object? current=Dereference(reference.Read());
        if(current is double or null){current=new List<object?>();reference.Write(current);}
        if(current is not List<object?> array)throw new Exception("array operation requires an array reference");
        object? element=array is TypedArrayValue typed?ConvertTypedItem(typed,value):value;
        if(atBeginning)array.Insert(0,element);else array.Add(element);
    }
    private void EnsureArrayIndex(List<object?> array,int index)
    {
        while(array.Count<=index)
            array.Add(array is TypedArrayValue typed?CreateArrayElement(typed):0d);
    }
    private object? CreateArrayElement(TypedArrayValue array)
    {
        if(array.ArrayDepth>1)return new TypedArrayValue(array.TypeName,array.ArrayDepth-1);
        return array.TypeName is null?0d:CreateRecord(array.TypeName,0);
    }
    private BebePingouin CreateIndexReference(object? target,object? key)
    {
        if(target is RecordValue record&&program.RecordTypes.TryGetValue(record.TypeName,out var recordInfo))
        {
            int memberIndex=Convert.ToInt32(key,CultureInfo.InvariantCulture);
            if((uint)memberIndex>=(uint)recordInfo.Fields.Count)throw new Exception($"property index {memberIndex} is outside troupeau {record.TypeName}");
            return CreateMemberReference(GetFieldRecord(record,recordInfo.Fields[memberIndex].Name),recordInfo.Fields[memberIndex].Name);
        }
        if(target is RecordValue anonymous&&anonymous.TypeName=="$anonymous")
        {
            int memberIndex=Convert.ToInt32(key,CultureInfo.InvariantCulture);
            if((uint)memberIndex>=(uint)anonymous.AnonymousFieldNames.Count)throw new Exception($"property index {memberIndex} is outside anonymous troupeau");
            return CreateMemberReference(anonymous,anonymous.AnonymousFieldNames[memberIndex]);
        }
        if(target is ClrObjectInstance{Instance:Colonie colony}&&key is string colonyKey)return CreateColonieReference(colony,colonyKey);
        if(target is Dictionary<string,object?> table&&key is string text)
        {
            int index=table.Keys.ToList().IndexOf(text);return CreateHashReference(table,index);
        }
        if(target is List<object?> array)
        {
            int index=Convert.ToInt32(key,CultureInfo.InvariantCulture);
            if(index<0)throw new Exception("array index cannot be negative");
            return CreateArrayReference(array,index);
        }
        throw new Exception("indexed reference requires an array or hash table");
    }
    private BebePingouin CreateArrayReference(List<object?> array,int index)=>new(()=>{if(array is TypedArrayValue)EnsureArrayIndex(array,index);return index<array.Count?array[index]:0d;},value=>{EnsureArrayIndex(array,index);array[index]=array is TypedArrayValue typed?ConvertTypedItem(typed,value):value;},$"array index {index}",()=>index>=0&&index<array.Count,advance:offset=>CreateArrayReference(array,index+offset));
    private static BebePingouin CreateHashReference(Dictionary<string,object?> table,int index)
    {
        string? KeyAt(){var keys=table.Keys.ToList();return index>=0&&index<keys.Count?keys[index]:null;}
        var key=KeyAt();return new BebePingouin(()=>{var current=KeyAt();return current is not null?table.GetValueOrDefault(current):0d;},value=>{var current=KeyAt()??throw new Exception("invalid hash reference");table[current]=value;},$"hash key {key}",()=>KeyAt() is not null,key,offset=>CreateHashReference(table,index+offset));
    }
    private static BebePingouin CreateColonieReference(Colonie colony,string key)=>new(()=>colony.GetValueOrDefault(key)??0d,value=>colony[key]=value,$"colonie key {key}",()=>colony.ContainsKey(key),key);
    private static object? Dereference(object? value)
    {
        int depth=0;
        while(true)
        {
            if(value is ClrObjectInstance{Instance:BebePingouin wrapped})value=wrapped;
            if(value is not BebePingouin reference)break;
            if(++depth>64)throw new Exception("cyclic reference chain");
            value=reference.Read();
        }
        return value;
    }
    private static BebePingouin? AsBebePingouin(object? value)=>value switch{BebePingouin reference=>reference,ClrObjectInstance{Instance:BebePingouin reference}=>reference,_=>null};
    private static object? GetMemberTarget(object? value)
    {
        while(value is BebePingouin reference)
        {
            var read=reference.Read();
            if(read is ClrObjectInstance{Instance:BebePingouin})return read;
            if(reference.Description=="baby penguin")return new ClrObjectInstance(typeof(BebePingouin),reference);
            value=read;
        }
        return value;
    }
    private RecordValue CreateRecord(string typeName,int depth)
    {
        if(depth>64)throw new Exception($"recursive troupeau initialization for {typeName}");
        if(!program.RecordTypes.TryGetValue(typeName,out var info))throw new Exception($"unknown troupeau type {typeName}");
        var value=new RecordValue(typeName);
        foreach(var field in info.Fields)
            if(!info.IsGivre&&!field.IsGivre)value.Fields[field.Name]=CreateFieldValue(field,depth+1);
        foreach(var method in info.Methods)
        {
            if(!program.LabelTargets.TryGetValue(method.LabelName??method.Name,out int target))throw new Exception($"machine method {method.Name} has no matching ASV label");
            value.Methods[method.IdentityKey??method.Name]=target;value.Methods[method.Name]=target;
            if(info.IsGivre||method.IsGivre){GetStaticRecord(typeName,0).Methods[method.IdentityKey??method.Name]=target;GetStaticRecord(typeName,0).Methods[method.Name]=target;}
        }
        if(info.ConstructorName is not null)
        {
            if(!program.LabelTargets.TryGetValue(info.ConstructorName,out int constructor))throw new Exception($"berger constructor {info.ConstructorName} has no matching ASV label");
            value.Methods["__constructor"]=constructor;
        }
        return value;
    }
    private static double Num(object? v){v=Dereference(v);if(v is ClrObjectInstance clr)v=clr.Instance;return v switch{MachineApingouin machine=>machine.EntryPoint,CharacterValue ch=>ch.Value,ChanceValue chance=>chance.Value,_=>Convert.ToDouble(v??0d,CultureInfo.InvariantCulture)};}
    private static double ToInteger(object? value)
    {
        value=Dereference(value);
        return value switch
        {
            GotoModuleInstance{TypeName:"fichier",Instance:FileStreamHandle file}=>file.IsOpen?1d:0d,
            CharacterValue character=>character.Value,
            ChanceValue chance=>Math.Truncate(chance.Value),
            string text=>ParseIntegerPrefix(text),
            List<object?> array=>array.Count,
            double number=>Math.Truncate(number),
            _=>0d
        };
    }
    private static double ParseIntegerPrefix(string text)
    {
        int index=0;while(index<text.Length&&char.IsWhiteSpace(text[index]))index++;
        int start=index;if(index<text.Length&&text[index] is '+' or '-')index++;
        int digits=index;while(index<text.Length&&char.IsDigit(text[index]))index++;
        return digits==index||!long.TryParse(text[start..index],NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out long value)?0d:value;
    }
    private static bool Truthy(object? v)=>v is string s?s.Length>0:Num(v)!=0;
    private static string Text(object? v){v=Dereference(v);return v switch{CharacterValue ch=>ch.Value.ToString(),ChanceValue chance=>chance.Value.ToString("F6",CultureInfo.InvariantCulture),ClrObjectInstance clr=>Convert.ToString(clr.Instance,CultureInfo.InvariantCulture)??"",_=>Convert.ToString(v,CultureInfo.InvariantCulture)??""};}
    private static void SetConsoleCursorVisible(bool visible)
    {
        if(OperatingSystem.IsBrowser()||Console.IsOutputRedirected)return;
        try{Console.CursorVisible=visible;}
        catch(IOException){}
        catch(PlatformNotSupportedException){}
    }
}
