namespace GotoPP;

// Stage 3: lower syntax nodes to instructions. Labels remain symbolic here.
internal sealed class BytecodeEmitter
{
    private readonly List<Instruction> instructions=[];
    private readonly Stack<string> breakTargets=[];
    private readonly Stack<string> continueTargets=[];
    private int loopNumber;
    private bool insideFunction;
    private HashSet<string> functionLocals=[];
    private readonly Dictionary<string,bool> constructorTypes=new(StringComparer.Ordinal);
    private readonly Dictionary<string,string> constructorLabels=new(StringComparer.Ordinal);
    private readonly Dictionary<string,string> clrVariables=new(StringComparer.Ordinal);
    private readonly HashSet<string> interfaceTypes=new(StringComparer.Ordinal);
    private readonly IReadOnlyDictionary<MethodCallExpression,string> resolvedMethods;
    private readonly IReadOnlyDictionary<UserCallExpression,string> resolvedUserCalls;
    private readonly Dictionary<string,FunctionStatement> functionDeclarations=new(StringComparer.Ordinal);
    public BytecodeEmitter(IReadOnlyDictionary<MethodCallExpression,string>? resolvedMethods=null,IReadOnlyDictionary<UserCallExpression,string>? resolvedUserCalls=null)
    {this.resolvedMethods=resolvedMethods??new Dictionary<MethodCallExpression,string>();this.resolvedUserCalls=resolvedUserCalls??new Dictionary<UserCallExpression,string>();}
    public IReadOnlyList<Instruction> Emit(ParsedProgram program)
    {
        foreach(var declaration in program.Statements.OfType<TypeUnionDeclarationStatement>())interfaceTypes.Add(declaration.QualifiedName);
        foreach(var function in program.Statements.OfType<FunctionStatement>().Concat(program.Statements.OfType<TypeDeclarationStatement>().SelectMany(type=>type.InlineFunctions??[])))functionDeclarations[function.Name]=function;
        var functionLabels=functionDeclarations.Keys.ToHashSet(StringComparer.Ordinal);
        foreach(var declaration in program.Statements.OfType<TypeDeclarationStatement>())
        {
            constructorTypes[declaration.QualifiedName]=false;
            string ownLabel=$"__method_{declaration.QualifiedName}_0{declaration.QualifiedName}";
            if(functionLabels.Contains(ownLabel))constructorLabels[declaration.QualifiedName]=ownLabel;
            else if(declaration.BaseTypeName is not null&&constructorLabels.TryGetValue(declaration.BaseTypeName,out var baseConstructor))constructorLabels[declaration.QualifiedName]=baseConstructor;
            if(constructorLabels.ContainsKey(declaration.QualifiedName))constructorTypes[declaration.QualifiedName]=!declaration.IsGivre;
        }
        foreach(var statement in program.Statements) EmitStatement(statement);
        instructions.Add(new(OpCode.Stop));
        return instructions;
    }
    private void EmitStatement(Statement statement)
    {
        switch(statement)
        {
            case LabelStatement label: instructions.Add(new(OpCode.LabelMark,label.Name,label.Line)); break;
            case CompilerLevelStatement: break; // The C# port implements the full supported grammar at every guru level.
            case StrictVariablesStatement: break;
            case BlockStatement block:
            {
                var previousClrVariables=block.IsLexicalScope?new Dictionary<string,string>(clrVariables,StringComparer.Ordinal):null;
                foreach(var child in block.Body)EmitStatement(child);
                if(previousClrVariables is not null){clrVariables.Clear();foreach(var pair in previousClrVariables)clrVariables.Add(pair.Key,pair.Value);}
                break;
            }
            case EmptyStatement: break;
            case ErrorHandlerStatement handler: instructions.Add(new(OpCode.SetErrorHandler,new LabelReference(handler.Label),handler.Line));break;
            case VariableDeclarationStatement declaration:
                if(declaration.IsZap&&declaration.Initializer is null)break;
                if(declaration.Initializer is null)instructions.Add(new(OpCode.Constant,declaration.ArrayDepth>0?new List<object?>():declaration.Type=="chaine"?"":declaration.Type=="caractere"?new CharacterValue('\0'):0d,declaration.Line));else EmitExpression(declaration.Initializer);
                EmitStore(declaration.Name,declaration.Line);break;
            case AnonymousTroupeauStatement declaration:
                instructions.Add(new(OpCode.NewAnonymousTroupeau,declaration.Properties,declaration.Line));
                EmitStore(declaration.Name,declaration.Line);break;
            case LoadModuleStatement module: instructions.Add(new(OpCode.LoadModule,module.Name,module.Line));break;
            case StopStatement stop: instructions.Add(new(OpCode.Stop,null,stop.Line)); break;
            case FinishTaskStatement finish: instructions.Add(new(OpCode.FinishTask,null,finish.Line));break;
            case JumpStatement jump: instructions.Add(new(OpCode.Jump,new LabelReference(jump.Label),jump.Line)); break;
            case ConditionalJumpStatement jump:
                EmitExpression(jump.Condition);
                if(jump.WhenZero)instructions.Add(new(OpCode.JumpIfFalse,new LabelReference(jump.Label),jump.Line));
                else {string skip=$"__conditional_jump_skip_{loopNumber++}";instructions.Add(new(OpCode.JumpIfFalse,new LabelReference(skip),jump.Line));instructions.Add(new(OpCode.Jump,new LabelReference(jump.Label),jump.Line));instructions.Add(new(OpCode.LabelMark,skip,jump.Line));}
                break;
            case TypeDeclarationStatement declaration:
                var methods=new List<RecordMethodInfo>();
                foreach(var method in declaration.Methods.GroupBy(method=>(method.Name,Owner:method.DeclaringTypeName??declaration.QualifiedName)).Select(group=>group.First()))
                {
                    string owner=method.DeclaringTypeName??declaration.QualifiedName;
                    var overloads=functionDeclarations.Values.Where(function=>function.ThisType==owner&&(function.CallableName??function.Name)==method.Name).ToArray();
                    if(overloads.Length==0)
                    {
                        string label=method.LabelName??$"__method_{owner}_{method.Name}";
                        methods.Add(method with{LabelName=label,IdentityKey=MethodIdentity.Create(method.Name,owner,method.ParameterTypes??[])});
                    }
                    else foreach(var overload in overloads)methods.Add(method with{LabelName=overload.Name,IdentityKey=MethodIdentity.Create(overload)});
                }
                instructions.Add(new(OpCode.TypeMetadata,new RecordTypeInfo(declaration.QualifiedName,declaration.Fields,methods,declaration.IsGivre,constructorLabels.GetValueOrDefault(declaration.QualifiedName)),declaration.Line));
                if(declaration.IsGivre&&declaration.HasBerger)
                {
                    instructions.Add(new(OpCode.LoadType,declaration.QualifiedName,declaration.Line));
                    instructions.Add(new(OpCode.CallMethod,new MethodCallSite("__constructor",0),declaration.Line));
                    instructions.Add(new(OpCode.Pop,null,declaration.Line));
                }
                foreach(var inlineFunction in declaration.InlineFunctions??[])EmitStatement(inlineFunction);
                break;
            case TypeUnionDeclarationStatement: break;
            case NewInstanceStatement instance:
                if(instance.IsZap){instructions.Add(new(OpCode.ZapRecord,new ZapInfo(instance.TypeName,instance.VariableName),instance.Line));break;}
                var constructorArguments=instance.ConstructorArguments??[];
                if(instance.ArrayDepth>0&&constructorArguments.Count>0)throw new Exception($"line {instance.Line}: array declaration cannot call a constructor");
                if(instance.TypeName=="TuerOgre"&&constructorArguments.Count>0)
                {
                    instructions.Add(new(OpCode.LoadType,"TuerOgre",instance.Line));
                    foreach(var argument in constructorArguments)EmitExpression(argument);
                    instructions.Add(new(OpCode.CallMethod,new MethodCallSite("Compiler",constructorArguments.Count),instance.Line));
                    EmitStore(instance.VariableName,instance.Line);break;
                }
                instructions.Add(new(instance.ArrayDepth==0?OpCode.NewRecord:OpCode.NewTypedArray,instance.ArrayDepth==0?instance.TypeName:new TypedArrayInfo(instance.TypeName,instance.ArrayDepth),instance.Line));
                if(constructorTypes.GetValueOrDefault(instance.TypeName))
                {
                    instructions.Add(new(OpCode.Duplicate,null,instance.Line));
                    foreach(var argument in constructorArguments)EmitExpression(argument);
                    instructions.Add(new(OpCode.CallMethod,new MethodCallSite("__constructor",constructorArguments.Count),instance.Line));
                    instructions.Add(new(OpCode.Pop,null,instance.Line));
                }
                else if(constructorArguments.Count>0)throw new Exception($"line {instance.Line}: troupeau {instance.TypeName} has no berger constructor");
                EmitStore(instance.VariableName,instance.Line);break;
            case ClrObjectDeclarationStatement declaration:
                if(interfaceTypes.Contains(declaration.TypeName))
                {
                    if(declaration.ConstructorArguments.Count>0)throw new Exception($"line {declaration.Line}: interface {declaration.TypeName} cannot have constructor arguments");
                    instructions.Add(new(OpCode.Constant,null,declaration.Line));EmitStore(declaration.VariableName,declaration.Line);break;
                }
                if(constructorTypes.ContainsKey(declaration.TypeName))
                {
                    instructions.Add(new(OpCode.NewRecord,declaration.TypeName,declaration.Line));
                    if(constructorTypes[declaration.TypeName])
                    {
                        instructions.Add(new(OpCode.Duplicate,null,declaration.Line));
                        foreach(var argument in declaration.ConstructorArguments)EmitExpression(argument);
                        instructions.Add(new(OpCode.CallMethod,new MethodCallSite("__constructor",declaration.ConstructorArguments.Count),declaration.Line));
                        instructions.Add(new(OpCode.Pop,null,declaration.Line));
                    }
                    else if(declaration.ConstructorArguments.Count>0)throw new Exception($"line {declaration.Line}: troupeau {declaration.TypeName} has no berger constructor");
                    EmitStore(declaration.VariableName,declaration.Line);break;
                }
                foreach(var argument in declaration.ConstructorArguments)EmitExpression(argument);
                instructions.Add(new(OpCode.NewClrObject,new ClrObjectCreationSite(declaration.TypeName,declaration.ConstructorArguments.Count),declaration.Line));
                clrVariables[declaration.VariableName]=declaration.TypeName;
                EmitStore(declaration.VariableName,declaration.Line);break;
            case AssignmentStatement assignment:
                if(assignment.Target is ReferenceExpression referenceTarget)
                {
                    EmitExpression(assignment.Value);EmitValue(referenceTarget.Target,assignment.Line);instructions.Add(new(OpCode.StoreReference,null,assignment.Line));break;
                }
                if(assignment.Target is MemberExpression memberTarget)
                {
                    if(assignment.Operator is "=+" or "=-" or "*=" or ":="){EmitExpression(memberTarget);EmitExpression(assignment.Value);EmitCompoundOperator(assignment.Operator,assignment.Line);}
                    else EmitExpression(assignment.Value);
                    EmitExpression(memberTarget.Target);instructions.Add(new(OpCode.StoreMember,memberTarget.Member,assignment.Line));break;
                }
                if(assignment.Target is ArrayIndexExpression target)
                {
                    if(assignment.Operator is "=+" or "=-" or "*=" or ":=")
                    {
                        EmitExpression(target); 
                        EmitExpression(assignment.Value);
                        EmitCompoundOperator(assignment.Operator,assignment.Line);
                    }
                    else { EmitExpression(assignment.Value);EmitExpression(target.Array);EmitExpression(target.Index); }
                    if(assignment.Operator is "=+" or "=-" or "*=" or ":="){EmitExpression(target.Array);EmitExpression(target.Index);}
                    string? rootName=assignment.Target is ArrayIndexExpression{Array:VariableExpression root}?root.Name:null;
                    instructions.Add(new(OpCode.StoreIndex,rootName,assignment.Line));
                }
                else
                {
                    var targetName=((VariableExpression)assignment.Target).Name;
                    if(assignment.Operator is "=+" or "=-" or "*=" or ":=")
                    {
                        instructions.Add(new(OpCode.Load,targetName,assignment.Line)); EmitExpression(assignment.Value);
                        EmitCompoundOperator(assignment.Operator,assignment.Line);
                    }
                    else EmitExpression(assignment.Value);
                    EmitStore(targetName,assignment.Line);
                }
                break;
            case ExpressionStatement expression:
                EmitExpression(expression.Value);if(expression.Value is not SecondaryStackTransferExpression&&expression.Value is not RandomJumpExpression{Returnable:false})instructions.Add(new(OpCode.Pop,null,expression.Line));break;
            case StackInstructionStatement stack:
                instructions.Add(new(OpCode.Pop,null,stack.Line));break;
            case ChanceSkipStatement chance:
                if(chance.Percent>0){string skip=$"__chance_skip_{loopNumber++}";instructions.Add(new(OpCode.SkipByChance,new ChanceSkipSite(chance.Percent,skip),chance.Line));EmitStatement(chance.Body);instructions.Add(new(OpCode.LabelMark,skip,chance.Line));}
                else EmitStatement(chance.Body);
                break;
            case CallStatement call:
                foreach(var argument in call.Arguments) EmitExpression(argument);
                instructions.Add(new(OpCode.Call,new CallSite(call.Name,call.Arguments.Count),call.Line)); break;
            case WhileStatement loop:
                var testLabel=$"__while_test_{loopNumber}"; var endLabel=$"__while_end_{loopNumber++}";
                instructions.Add(new(OpCode.LabelMark,testLabel,loop.Line));
                EmitExpression(loop.Condition);
                instructions.Add(new(OpCode.JumpIfFalse,new LabelReference(endLabel),loop.Line));
                breakTargets.Push(endLabel);
                continueTargets.Push(testLabel);
                foreach(var child in loop.Body) EmitStatement(child);
                continueTargets.Pop();
                breakTargets.Pop();
                instructions.Add(new(OpCode.Jump,new LabelReference(testLabel),loop.Line));
                instructions.Add(new(OpCode.LabelMark,endLabel,loop.Line));
                break;
            case ForEachStatement loop: EmitForEach(loop);break;
            case ForStatement loop: EmitFor(loop);break;
            case IfStatement conditional:
                int ifId=loopNumber++; string elseLabel=$"__if_else_{ifId}",afterLabel=$"__if_end_{ifId}";
                EmitExpression(conditional.Condition);
                instructions.Add(new(OpCode.JumpIfFalse,new LabelReference(elseLabel),conditional.Line));
                foreach(var child in conditional.ThenBody)EmitStatement(child);
                if(conditional.ElseBody.Count>0)instructions.Add(new(OpCode.Jump,new LabelReference(afterLabel),conditional.Line));
                instructions.Add(new(OpCode.LabelMark,elseLabel,conditional.Line));
                foreach(var child in conditional.ElseBody)EmitStatement(child);
                if(conditional.ElseBody.Count>0)instructions.Add(new(OpCode.LabelMark,afterLabel,conditional.Line));
                break;
            case TypeTestStatement typeTest:
                int typeTestId=loopNumber++;string typeTestEnd=$"__type_test_end_{typeTestId}";
                instructions.Add(new(OpCode.Load,typeTest.VariableName,typeTest.Line));
                instructions.Add(new(OpCode.IsType,new TypeTestInfo(typeTest.TypeName,typeTest.IsClrType),typeTest.Line));
                instructions.Add(new(OpCode.JumpIfFalse,new LabelReference(typeTestEnd),typeTest.Line));
                foreach(var child in typeTest.Body)EmitStatement(child);
                instructions.Add(new(OpCode.LabelMark,typeTestEnd,typeTest.Line));
                break;
            case SwitchStatement selection: EmitSwitch(selection); break;
            case TypeSwitchStatement typeSelection: EmitTypeSwitch(typeSelection);break;
            case BreakStatement stop:
                if(breakTargets.Count==0)throw new Exception($"line {stop.Line}: arret is only valid inside a loop or switch");
                instructions.Add(new(OpCode.Jump,new LabelReference(breakTargets.Peek()),stop.Line));break;
            case ContinueStatement next:
                if(continueTargets.Count==0)throw new Exception($"line {next.Line}: continue is only valid inside a loop");
                instructions.Add(new(OpCode.Jump,new LabelReference(continueTargets.Peek()),next.Line));break;
            case FunctionStatement function:
                string afterFunction=$"__after_function_{loopNumber++}";
                instructions.Add(new(OpCode.Jump,new LabelReference(afterFunction),function.Line));
                instructions.Add(new(OpCode.LabelMark,function.Name,function.Line));
                instructions.Add(new(OpCode.FunctionMetadata,new FunctionInfo(function.Name,function.Parameters,function.ThisType,function.IsGivre),function.Line));
                bool previous=insideFunction;var previousLocals=functionLocals;insideFunction=true;functionLocals=CollectFunctionLocals(function);
                foreach(var child in function.Body)EmitStatement(child);
                instructions.Add(new(OpCode.Constant,0d,function.Line));instructions.Add(new(OpCode.Return,null,function.Line));
                insideFunction=previous;functionLocals=previousLocals;
                instructions.Add(new(OpCode.LabelMark,afterFunction,function.Line));break;
            case ReturnStatement ret:
                if(ret.Value is null)instructions.Add(new(OpCode.Constant,0d,ret.Line));else EmitExpression(ret.Value);
                instructions.Add(new(OpCode.Return,null,ret.Line));break;
            default: throw new InvalidOperationException($"No bytecode lowering for {statement.GetType().Name}");
        }
    }
    private void EmitStore(string name,int line,bool forceLocal=false)
    {
        bool local=forceLocal||insideFunction&&functionLocals.Contains(name);
        if(clrVariables.TryGetValue(name,out var typeName))instructions.Add(new(OpCode.StoreClr,new ClrVariableStoreSite(name,typeName,local),line));
        else instructions.Add(new(local?OpCode.StoreLocal:OpCode.Store,name,line));
    }
    private static HashSet<string> CollectFunctionLocals(FunctionStatement function)
    {
        var result=new HashSet<string>(function.Parameters,StringComparer.Ordinal);
        void Visit(Statement statement)
        {
            switch(statement)
            {
                case VariableDeclarationStatement variable:result.Add(variable.Name);break;
                case NewInstanceStatement instance:result.Add(instance.VariableName);break;
                case BlockStatement block:VisitMany(block.Body);break;
                case ForEachStatement loop:result.Add(loop.Variable);VisitMany(loop.Body);break;
                case ForStatement loop:Visit(loop.Initializer);VisitMany(loop.Body);break;
                case WhileStatement loop:VisitMany(loop.Body);break;
                case IfStatement conditional:VisitMany(conditional.ThenBody);VisitMany(conditional.ElseBody);break;
                case TypeTestStatement typeTest:VisitMany(typeTest.Body);break;
                case ChanceSkipStatement chance:Visit(chance.Body);break;
                case SwitchStatement selection:foreach(var item in selection.Cases)VisitMany(item.Body);break;
                case TypeSwitchStatement selection:foreach(var item in selection.Cases)VisitMany(item.Body);break;
            }
        }
        void VisitMany(IEnumerable<Statement> statements){foreach(var statement in statements)Visit(statement);}
        VisitMany(function.Body);return result;
    }
    private void EmitSwitch(SwitchStatement selection)
    {
        int id=loopNumber++;string end=$"__switch_end_{id}",selector=$"__switch_value_{id}";
        var caseLabels=selection.Cases.Select((_,i)=>$"__switch_case_{id}_{i}").ToArray();
        EmitExpression(selection.Value);instructions.Add(new(OpCode.ToInteger,null,selection.Line));EmitStore(selector,selection.Line,insideFunction);
        for(int i=0;i<selection.Cases.Count;i++)
        {
            var item=selection.Cases[i];if(item.Value is null)continue;
            instructions.Add(new(OpCode.Load,selector,selection.Line));
            if(!int.TryParse(item.Value,out int value))throw new Exception($"line {selection.Line}: GOTOMULTIPLE case must be an integer");
            instructions.Add(new(OpCode.Constant,(double)value,selection.Line));
            instructions.Add(new(OpCode.Compare,"eg",selection.Line));
            string next=$"__switch_next_{id}_{i}";
            instructions.Add(new(OpCode.JumpIfFalse,new LabelReference(next),selection.Line));
            instructions.Add(new(OpCode.Jump,new LabelReference(caseLabels[i]),selection.Line));
            instructions.Add(new(OpCode.LabelMark,next,selection.Line));
        }
        int defaultIndex=selection.Cases.ToList().FindIndex(c=>c.Value is null);
        instructions.Add(new(OpCode.Jump,new LabelReference(defaultIndex<0?end:caseLabels[defaultIndex]),selection.Line));
        breakTargets.Push(end);
        for(int i=0;i<selection.Cases.Count;i++)
        {
            instructions.Add(new(OpCode.LabelMark,caseLabels[i],selection.Line));
            foreach(var statement in selection.Cases[i].Body)EmitStatement(statement);
        }
        breakTargets.Pop();
        instructions.Add(new(OpCode.LabelMark,end,selection.Line));
    }
    private void EmitTypeSwitch(TypeSwitchStatement selection)
    {
        int id=loopNumber++;string end=$"__type_switch_end_{id}";
        var caseLabels=selection.Cases.Select((_,i)=>$"__type_switch_case_{id}_{i}").ToArray();
        for(int i=0;i<selection.Cases.Count;i++)
        {
            var item=selection.Cases[i];if(item.TypeName is null)continue;
            string next=$"__type_switch_next_{id}_{i}";
            instructions.Add(new(OpCode.Load,selection.VariableName,selection.Line));
            instructions.Add(new(OpCode.IsType,new TypeTestInfo(item.TypeName,item.IsClrType),selection.Line));
            instructions.Add(new(OpCode.JumpIfFalse,new LabelReference(next),selection.Line));
            instructions.Add(new(OpCode.Jump,new LabelReference(caseLabels[i]),selection.Line));
            instructions.Add(new(OpCode.LabelMark,next,selection.Line));
        }
        int defaultIndex=selection.Cases.ToList().FindIndex(item=>item.TypeName is null);
        instructions.Add(new(OpCode.Jump,new LabelReference(defaultIndex<0?end:caseLabels[defaultIndex]),selection.Line));
        breakTargets.Push(end);
        for(int i=0;i<selection.Cases.Count;i++)
        {
            instructions.Add(new(OpCode.LabelMark,caseLabels[i],selection.Line));
            foreach(var statement in selection.Cases[i].Body)EmitStatement(statement);
            instructions.Add(new(OpCode.Jump,new LabelReference(end),selection.Line));
        }
        breakTargets.Pop();instructions.Add(new(OpCode.LabelMark,end,selection.Line));
    }
    private void EmitForEach(ForEachStatement loop)
    {
        int id=loopNumber++;string check=$"__foreach_check_{id}",step=$"__foreach_step_{id}",finish=$"__foreach_end_{id}",tableau="tableau",indice="indice";
        EmitExpression(loop.Collection);EmitStore(tableau,loop.Line,insideFunction);
        instructions.Add(new(OpCode.Constant,0d,loop.Line));EmitStore(indice,loop.Line,insideFunction);
        instructions.Add(new(OpCode.LabelMark,check,loop.Line));
        instructions.Add(new(OpCode.Load,indice,loop.Line));instructions.Add(new(OpCode.Load,tableau,loop.Line));instructions.Add(new(OpCode.Length,null,loop.Line));instructions.Add(new(OpCode.Compare,"inf",loop.Line));instructions.Add(new(OpCode.JumpIfFalse,new LabelReference(finish),loop.Line));
        instructions.Add(new(OpCode.Load,tableau,loop.Line));instructions.Add(new(OpCode.Load,indice,loop.Line));instructions.Add(new(OpCode.LoadIndex,null,loop.Line));EmitStore(loop.Variable,loop.Line,insideFunction);
        breakTargets.Push(finish);continueTargets.Push(step);foreach(var child in loop.Body)EmitStatement(child);continueTargets.Pop();breakTargets.Pop();
        instructions.Add(new(OpCode.LabelMark,step,loop.Line));instructions.Add(new(OpCode.Load,indice,loop.Line));instructions.Add(new(OpCode.Constant,1d,loop.Line));instructions.Add(new(OpCode.Add,null,loop.Line));EmitStore(indice,loop.Line,insideFunction);instructions.Add(new(OpCode.Jump,new LabelReference(check),loop.Line));instructions.Add(new(OpCode.LabelMark,finish,loop.Line));
    }
    private void EmitFor(ForStatement loop)
    {
        int id=loopNumber++;string check=$"__for_check_{id}",step=$"__for_step_{id}",finish=$"__for_end_{id}";
        EmitStatement(loop.Initializer);
        instructions.Add(new(OpCode.LabelMark,check,loop.Line));EmitExpression(loop.Condition);instructions.Add(new(OpCode.JumpIfFalse,new LabelReference(finish),loop.Line));
        breakTargets.Push(finish);continueTargets.Push(step);foreach(var child in loop.Body)EmitStatement(child);continueTargets.Pop();breakTargets.Pop();
        instructions.Add(new(OpCode.LabelMark,step,loop.Line));EmitStatement(loop.Step);instructions.Add(new(OpCode.Jump,new LabelReference(check),loop.Line));instructions.Add(new(OpCode.LabelMark,finish,loop.Line));
    }
    private void EmitCompoundOperator(string op,int line)=>instructions.Add(new(op switch { "=+"=>OpCode.Add,"=-"=>OpCode.Subtract,"*="=>OpCode.Multiply,_=>OpCode.Divide },null,line));
    private void EmitExpression(Expression expression)
    {
        switch(expression)
        {
            case LiteralExpression literal: instructions.Add(new(OpCode.Constant,literal.Value,literal.Line)); break;
            case LabelValueExpression label: instructions.Add(new(OpCode.Constant,new LabelReference(label.Name),label.Line));break;
            case DuplicateExpression duplicate: instructions.Add(new(OpCode.Duplicate,null,duplicate.Line));break;
            case BabyExpression baby: instructions.Add(new(OpCode.NewBaby,null,baby.Line));break;
            case StackProgramExpression sequence: foreach(var operation in sequence.Operations)if(operation is null)instructions.Add(new(OpCode.Pop,null,sequence.Line));else EmitExpression(operation);break;
            case StackOperatorExpression postfix:
                if(postfix.Operator is "inf" or "sup" or "diff" or "eg" or "infeg" or "supeg")instructions.Add(new(OpCode.Compare,postfix.Operator,postfix.Line));
                else instructions.Add(new(postfix.Operator switch {"+"=>OpCode.Add,"++"=>OpCode.SuperPlus,"-"=>OpCode.Subtract,"MULTIPLICATION"=>OpCode.Multiply,":"=>OpCode.Divide,"RESTEDELADIVISIONPAR"=>OpCode.Modulo,"|*"=>OpCode.BitwiseAnd,"|+"=>OpCode.BitwiseOr,"|<"=>OpCode.ShiftLeft,"|>"=>OpCode.ShiftRight,"_"=>OpCode.Concat,"et"=>OpCode.LogicalAnd,"ou"=>OpCode.LogicalOr,_=>throw new InvalidOperationException($"Unsupported postfix operator {postfix.Operator}")},null,postfix.Line));
                break;
            case SecondaryStackTransferExpression transfer:
                EmitExpression(transfer.Value);instructions.Add(new(transfer.Operation switch{"@+"=>OpCode.SecondaryPush,"@+*"=>OpCode.SecondaryPushAll,"@-"=>OpCode.SecondaryPop,"@-*"=>OpCode.SecondaryPopAll,"@:"=>OpCode.SecondaryPeek,"@:*"=>OpCode.SecondaryPeekAll,_=>throw new InvalidOperationException($"Unsupported secondary stack operation {transfer.Operation}")},null,transfer.SourceLine));break;
            case SecondaryStackReadExpression secondaryRead:
                instructions.Add(new(secondaryRead.Operation switch{"@-"=>OpCode.SecondaryPop,"@-*"=>OpCode.SecondaryPopAll,"@:"=>OpCode.SecondaryPeek,"@:*"=>OpCode.SecondaryPeekAll,_=>throw new InvalidOperationException($"Unsupported secondary stack operation {secondaryRead.Operation}")},null,secondaryRead.SourceLine));break;
            case RandomJumpExpression randomJump:
                foreach(var target in randomJump.Targets){if(target.DynamicTarget is not null)EmitExpression(target.DynamicTarget);EmitExpression(target.Probability);}
                instructions.Add(new(OpCode.RandomJump,new RandomJumpSite(randomJump.Targets.Select(target=>(target.Label,target.DynamicTarget is not null)).ToArray(),randomJump.Returnable),randomJump.SourceLine));break;
            case SpawnTaskExpression task:instructions.Add(new(OpCode.SpawnTask,new LabelReference(task.Label),task.SourceLine));break;
            case VariableExpression variable: EmitReference(variable,variable.Line); break;
            case TypeExpression type: instructions.Add(new(OpCode.LoadType,type.Name,type.Line));break;
            case ReferenceExpression reference: EmitValue(reference.Target,reference.Line); break;
            case UnaryExpression unary: EmitExpression(unary.Operand); instructions.Add(new(unary.Operator switch { "-"=>OpCode.Negate,"~"=>OpCode.Negate,"non"=>OpCode.LogicalNot,"enentier"=>OpCode.ToInteger,"nimportequoitochances"=>OpCode.ToChance,"encaractere"=>OpCode.ToCharacter,"#"=>OpCode.Dereference,"key"=>OpCode.ReferenceKey,"estrefvalide"=>OpCode.IsReferenceValid,"existe"=>OpCode.Exists,_=>throw new InvalidOperationException($"Unsupported unary operator {unary.Operator}")},null,unary.Line)); break;
            case LengthExpression length: EmitExpression(length.Value);instructions.Add(new(OpCode.Length,null,length.Line));break;
            case ParameterCountExpression count: instructions.Add(new(OpCode.ParameterCount,null,count.Line));break;
            case ThisExpression self: instructions.Add(new(OpCode.LoadThis,null,self.Line));break;
            case BinaryExpression binary:
                if(binary.Operator is "et" or "ou") { EmitLogical(binary); break; }
                EmitExpression(binary.Left); EmitExpression(binary.Right);
                if(binary.Operator is "inf" or "sup" or "diff" or "eg" or "infeg" or "supeg") instructions.Add(new(OpCode.Compare,binary.Operator,binary.Line));
                else instructions.Add(new(binary.Operator switch { "+"=>OpCode.Add,"++"=>OpCode.SuperPlus,"-"=>OpCode.Subtract,"MULTIPLICATION"=>OpCode.Multiply,":"=>OpCode.Divide,"RESTEDELADIVISIONPAR"=>OpCode.Modulo,"|*"=>OpCode.BitwiseAnd,"|+"=>OpCode.BitwiseOr,"|<"=>OpCode.ShiftLeft,"|>"=>OpCode.ShiftRight,"_"=>OpCode.Concat,_=>throw new InvalidOperationException($"Unsupported operator {binary.Operator}")},null,binary.Line));
                break;
            case CallExpression call:
                foreach(var argument in call.Arguments) EmitExpression(argument);
                instructions.Add(new(OpCode.Call,new CallSite(call.Name,call.Arguments.Count),call.Line)); break;
            case BebeExpression bebe:
                instructions.Add(new(OpCode.NewRecord,bebe.TypeName,bebe.Line));
                if(constructorTypes.GetValueOrDefault(bebe.TypeName))
                {
                    instructions.Add(new(OpCode.Duplicate,null,bebe.Line));
                    foreach(var argument in bebe.Arguments)EmitExpression(argument);
                    instructions.Add(new(OpCode.CallMethod,new MethodCallSite("__constructor",bebe.Arguments.Count),bebe.Line));
                    instructions.Add(new(OpCode.Pop,null,bebe.Line));
                }
                else if(bebe.Arguments.Count>0)throw new Exception($"line {bebe.Line}: troupeau {bebe.TypeName} has no berger constructor");
                break;
            case UserCallExpression call:
                foreach(var argument in call.Arguments)EmitExpression(argument);
                instructions.Add(new(OpCode.CallUser,new UserCallSite(resolvedUserCalls.GetValueOrDefault(call,call.Name),call.Arguments.Count),call.Line));break;
            case MethodCallExpression call:
                EmitExpression(call.Target);foreach(var argument in call.Arguments)EmitExpression(argument);
                instructions.Add(new(OpCode.CallMethod,new MethodCallSite(call.Method,call.Arguments.Count,resolvedMethods.GetValueOrDefault(call)),call.Line));break;
            case ArrayIndexExpression index: EmitReference(index,index.Line);break;
            case MemberExpression member: EmitReference(member,member.Line);break;
            default: throw new InvalidOperationException($"No bytecode lowering for {expression.GetType().Name}");
        }
    }
    private void EmitReference(Expression target,int line)
    {
        switch(target)
        {
            case VariableExpression variable: instructions.Add(new(OpCode.ReferenceVariable,variable.Name,line));break;
            case MemberExpression member: EmitExpression(member.Target);instructions.Add(new(OpCode.ReferenceMember,member.Member,line));break;
            case ArrayIndexExpression index: EmitExpression(index.Array);EmitExpression(index.Index);instructions.Add(new(OpCode.ReferenceIndex,null,line));break;
            default: throw new Exception($"line {line}: reference target is not assignable");
        }
    }
    private void EmitValue(Expression target,int line)
    {
        switch(target)
        {
            case VariableExpression variable: instructions.Add(new(OpCode.Load,variable.Name,line));break;
            case MemberExpression member: EmitExpression(member.Target);instructions.Add(new(OpCode.LoadMember,member.Member,line));break;
            case ArrayIndexExpression index: EmitExpression(index.Array);EmitExpression(index.Index);instructions.Add(new(OpCode.LoadIndex,null,line));break;
            default: EmitExpression(target);break;
        }
    }
    private void EmitLogical(BinaryExpression binary)
    {
        int id=loopNumber++;
        string alternative=$"__logic_alternative_{id}",end=$"__logic_end_{id}";
        EmitExpression(binary.Left);
        if(binary.Operator=="et")
        {
            instructions.Add(new(OpCode.JumpIfFalse,new LabelReference(alternative),binary.Line));
            EmitExpression(binary.Right);
            instructions.Add(new(OpCode.Jump,new LabelReference(end),binary.Line));
            instructions.Add(new(OpCode.LabelMark,alternative,binary.Line));
            instructions.Add(new(OpCode.Constant,0d,binary.Line));
        }
        else
        {
            instructions.Add(new(OpCode.JumpIfFalse,new LabelReference(alternative),binary.Line));
            instructions.Add(new(OpCode.Constant,1d,binary.Line));
            instructions.Add(new(OpCode.Jump,new LabelReference(end),binary.Line));
            instructions.Add(new(OpCode.LabelMark,alternative,binary.Line));
            EmitExpression(binary.Right);
        }
        instructions.Add(new(OpCode.LabelMark,end,binary.Line));
    }
}

internal sealed record LabelReference(string Name);
