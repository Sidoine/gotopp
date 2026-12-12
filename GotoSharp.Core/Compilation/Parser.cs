using System.Globalization;

namespace GotoPP;

// Stage 2: turn lexer tokens into a small syntax tree, without emitting bytecode.
internal sealed class Parser
{
    private readonly IReadOnlyList<Token> tokens;
    private readonly HashSet<string> externalTypeNames;
    private readonly Func<int,string> namespaceForLine;
    private readonly Dictionary<string,List<string>> recordTypesByShortName=new(StringComparer.Ordinal);
    public Parser(IReadOnlyList<Token> tokens,IEnumerable<string>? moduleTypes=null,Func<int,string>? namespaceForLine=null,int initialGuruLevel=1)
    {
        this.tokens=tokens;externalTypeNames=new(moduleTypes??[],StringComparer.Ordinal);this.namespaceForLine=namespaceForLine??(_=>"");guruLevel=initialGuruLevel;
        externalTypeNames.Add("TuerOgre");
        declaredVariables.UnionWith(["TexteErreur","parametre","entreestd","sortiestd","erreurstd","TOUCHEBAS","TOUCHEHAUT","TOUCHEGAUCHE","TOUCHEDROITE","TOUCHEECHAP"]);
    }
    private int position;
    private readonly Dictionary<string,TypeDeclarationStatement> recordDefinitions=new(StringComparer.Ordinal);
    private readonly Dictionary<string,TypeUnionDeclarationStatement> interfaceDefinitions=new(StringComparer.Ordinal);
    private readonly HashSet<string> declaredVariables=new(StringComparer.Ordinal);
    private readonly Stack<Dictionary<string,string>> blockVariableScopes=[];
    private int blockScopeNumber;
    private readonly Dictionary<string,string> numericConstants=new(StringComparer.Ordinal);
    private readonly Dictionary<string,double> constants=new(StringComparer.Ordinal);
    private readonly Dictionary<string,int> functionLabelCounts=new(StringComparer.Ordinal);
    private bool strictVariables;
    private string? currentFunctionName;
    private string? currentFunctionThisType;
    private bool parsingElseIfBranch;
    private int guruLevel=1;
    private Token Current => tokens[position];
    private Token Peek(int offset) => tokens[Math.Min(position + offset, tokens.Count - 1)];
    private Token Next() => tokens[position++];

    public ParsedProgram Parse()
    {
        var statements = new List<Statement>();
        while (Current.Kind != TokenKind.End)
        {
            if (Take(TokenKind.NewLine)) continue;
            statements.Add(ParseStatement());
            if(Take("/"))continue;
            if (Current.Kind is not (TokenKind.NewLine or TokenKind.End)) throw Error($"unexpected token {Current.Text}");
            Take(TokenKind.NewLine);
        }
        return new(statements);
    }

    private Statement ParseStatement()
    {
        if(Current.Kind==TokenKind.Probability)
        {
            var token=Next();if(!int.TryParse(token.Text,out int percent)||percent>100)throw Error("skip percentage must be between 0 and 100",token);
            return new ChanceSkipStatement(percent,ParseStatement(),token.Line);
        }
        if(IsName("BLOC"))
        {
            var start=Next();if(!Take(TokenKind.NewLine)&&Current.Kind!=TokenKind.End)throw Error("expected end of line after BLOC",Current);
            var visibleVariables=new HashSet<string>(declaredVariables,StringComparer.Ordinal);
            var visibleConstants=new Dictionary<string,double>(constants,StringComparer.Ordinal);
            var visibleNumericConstants=new Dictionary<string,string>(numericConstants,StringComparer.Ordinal);
            blockVariableScopes.Push(new Dictionary<string,string>(StringComparer.Ordinal));
            var body=ParseUntil("FINBLOC");if(!IsName("FINBLOC"))throw Error("BLOC has no matching FINBLOC",start);Next();
            blockVariableScopes.Pop();
            declaredVariables.Clear();declaredVariables.UnionWith(visibleVariables);
            constants.Clear();foreach(var pair in visibleConstants)constants.Add(pair.Key,pair.Value);
            numericConstants.Clear();foreach(var pair in visibleNumericConstants)numericConstants.Add(pair.Key,pair.Value);
            return new BlockStatement(body,start.Line,true);
        }
        if(IsName("AC"))return new EmptyStatement(Next().Line);
        if (Current.Kind == TokenKind.Label && Peek(1).Text==":") return ParseFunction();
        if(Current.Text=="%"&&Peek(1).Text=="%"&&Peek(2).Kind==TokenKind.Name)
        {
            if(currentFunctionName is null)throw Error("local label is only valid inside an ASV function");
            Next();Next();var local=Next();return new LabelStatement(LocalLabel(currentFunctionName,local.Text),local.Line);
        }
        if (Current.Kind == TokenKind.Label)
        {
            var t=Next();var label=new LabelStatement(currentFunctionName is null?t.Text:LocalLabel(currentFunctionName,t.Text),t.Line);
            if(Current.Kind is not (TokenKind.NewLine or TokenKind.End)&&Current.Line==t.Line)
                return new BlockStatement([label,ParseStatement()],t.Line);
            return label;
        }
        if(IsName("pastrespermissif")){var token=Next();RequireGuru(3,token);strictVariables=true;return new StrictVariablesStatement(token.Line);}
        if(IsName("encasderreurGOTO"))
        {
            var token=Next();RequireGuru(2,token);Need("%");bool local=Take("%");var label=Need(TokenKind.Name,"label name after encasderreurGOTO");
            if(local&&currentFunctionName is null)throw Error("local error label is only valid inside an ASV function",label);
            return new ErrorHandlerStatement(local?LocalLabel(currentFunctionName!,label.Text):label.Text,token.Line);
        }
        if (IsName("niveaugourou")) { var keyword=Next();RequireGuru(3,keyword);var level=Need(TokenKind.GuruLevel,"compiler level 0 through 3");if(!int.TryParse(level.Text,out int value)||value>3)throw Error("compiler level must be between 0 and 3",level);guruLevel=value;return new CompilerLevelStatement(value,keyword.Line); }
        if(IsName("bush")||IsName("deubeulyou"))return ParseConstantDeclaration();
        if(Current.Kind==TokenKind.Name&&Peek(1).Text=="="&&Peek(2).Kind==TokenKind.Name&&Peek(3).Text is "ou" or "et"&&Peek(4).Kind==TokenKind.Name)
            return ParseTypeUnionDeclaration();
        if(Current.Kind==TokenKind.Name&&TryReadClrTypeDeclaration(out int clrTypeTokenCount))
        {
            var type=Next();var typeName=type.Text;
            for(int i=1;i<clrTypeTokenCount;i+=2){Next();typeName+="."+Next().Text;}
            typeName=ResolveTypeName(typeName,type.Line)??typeName;
            Next();var variable=Next();declaredVariables.Add(variable.Text);string variableName=DeclareBlockVariable(variable.Text);
            IReadOnlyList<Expression> arguments=Take("(")?ParseCallArgumentsAfterOpen():[];
            return new ClrObjectDeclarationStatement(typeName,variableName,arguments,type.Line);
        }
        if(Current.Kind==TokenKind.Name&&IsScalarType(Current.Text)&&Peek(1).Kind==TokenKind.Name)
        {
            var type=Next();bool zap=IsName("zap");if(zap)Next();var variable=Need(TokenKind.Name,"variable name after scalar type");declaredVariables.Add(variable.Text);string variableName=zap?ResolveBlockVariable(variable.Text):DeclareBlockVariable(variable.Text);Expression? initializer=null;int arrayDepth=0;
            while(Take("<")){Need(">");arrayDepth++;}while(Take("[")){Need("]");arrayDepth++;}
            if(Take("="))initializer=ParseExpression();
            else if(Current.Text is "=+" or "=-" or "*=" or ":=")
            {
                string op=Next().Text;string binary=op switch{"=+"=>"+","=-"=>"-","*="=>"MULTIPLICATION",_=>":"};
                initializer=new BinaryExpression(binary,new VariableExpression(variableName,variable.Line),ParseExpression(),variable.Line);
            }
            RegisterNumericConstant(variableName,initializer);
            return new VariableDeclarationStatement(variableName,type.Text,initializer,type.Line,zap,arrayDepth);
        }
        if(Current.Kind==TokenKind.Name&&ResolveTypeName(Current.Text,Current.Line) is null&&Peek(1).Kind==TokenKind.Name&&Peek(2).Kind==TokenKind.Operator&&Peek(2).Text is "=" or "==" or "=+" or "=-" or "*=" or ":=")
        {
            // GOTO++ permits user-defined scalar type names in declarations.
            var type=Next();var variable=Next();declaredVariables.Add(variable.Text);string variableName=DeclareBlockVariable(variable.Text);string op=Next().Text;Expression initializer=ParseExpression();
            if(op!="=")initializer=new BinaryExpression(op switch{"=+"=>"+","=-"=>"-","*="=>"MULTIPLICATION",_=>":"},new VariableExpression(variableName,variable.Line),initializer,variable.Line);
            RegisterNumericConstant(variableName,initializer);
            return new VariableDeclarationStatement(variableName,type.Text,initializer,type.Line);
        }
        if(IsName("troupeau")){RequireGuru(2,Current);return ParseRecordType();}
        if (IsName("GOTOFIN")) {RequireGuru(3,Current);return new StopStatement(Next().Line);}
        if(IsName("GOTOFINTACHE")){RequireGuru(2,Current);return new FinishTaskStatement(Next().Line);}
        if(IsName("GOTOUNIVERSPARALLELEouizzz")){var task=Next();var expression=ParseSpawnTask(task);return new ExpressionStatement(expression,task.Line);}
        if (IsName("GOTOPASMALIN")) { var t=Next();RequireGuru(1,t); Need("%");bool local=Take("%");var label=Need(TokenKind.Name,"label name");if(local&&currentFunctionName is null)throw Error("local label is only valid inside an ASV function",label);return new JumpStatement(local?LocalLabel(currentFunctionName!,label.Text):label.Text,t.Line); }
        if (IsName("GOTONULPOURLESNULS")) return ParseConditionalJump(true);
        if (IsName("GOTONONNULPOURLESNULS")) return ParseConditionalJump(false);
        if (IsName("TantQue")) {RequireGuru(0,Current);return ParseWhile();}
        if(IsName("costaud")){RequireGuru(0,Current);return ParseFor();}
        if(IsName("PouCharque")){RequireGuru(0,Current);return ParseForEach();}
        if (IsName("AUTOGOTOZ")) {RequireGuru(0,Current);return ParseIf();}
        if (IsName("GOTOZAP")) return ParseTypeTest();
        if (IsName("GOTOZAPMULTIPLE")) return ParseTypeSwitch();
        if (IsName("GOTOMULTIPLE")) {RequireGuru(0,Current);return ParseSwitch();}
        if (IsName("arret")) {RequireGuru(0,Current);return new BreakStatement(Next().Line);}
        if (IsName("continue")) {RequireGuru(0,Current);return new ContinueStatement(Next().Line);}
        if(IsName("suppr")){var token=Next();RequireGuru(3,token);return new StackInstructionStatement("suppr",token.Line);}
        if (IsName("REGOTO")) { var t=Next();RequireGuru(2,t);return new ReturnStatement(Current.Kind is TokenKind.NewLine or TokenKind.End?null:ParseExpression(),t.Line); }
        if(Current.Text=="&"&&Peek(1).Kind==TokenKind.Name&&!(Peek(2).Text=="@"&&IsSecondaryStackOperator(Peek(3).Text)))
        {
            int line=Current.Line;if(constants.ContainsKey(Peek(1).Text))throw Error($"cannot assign to constant {Peek(1).Text}",Peek(1));CheckVariable(Peek(1));var target=ParseExpression();
            if(Current.Kind is TokenKind.NewLine or TokenKind.End)return new ExpressionStatement(target,line);
            if(Current.Text=="="){Next();return new AssignmentStatement(target,"=",ParseExpression(),line);}
            if(Current.Kind==TokenKind.Name&&Peek(1).Text=="(")
            {
                var function=Next();var arguments=ParseCallArguments().ToList();
                arguments.Insert(0,target);
                arguments.AddRange(ParseImplicitCallArguments());
                return new CallStatement(function.Text,arguments,function.Line);
            }
            throw Error("a reference assignment requires =",Current);
        }
        if(Current.Kind==TokenKind.Name&&ResolveTypeName(Current.Text,Current.Line) is string declaredType&&Peek(1).Kind==TokenKind.Name)
        {
            var type=Next();bool isZap=IsName("zap")||IsName("sauvage");if(isZap)Next();var variable=Need(TokenKind.Name,"variable name after troupeau type");int arrayDepth=0;
            declaredVariables.Add(variable.Text);string variableName=isZap?ResolveBlockVariable(variable.Text):DeclareBlockVariable(variable.Text);
            while(Take("<")){Need(">");arrayDepth++;}while(Take("[")){Need("]");arrayDepth++;}
            if(Take("="))return new VariableDeclarationStatement(variableName,declaredType,ParseExpression(),type.Line);
            IReadOnlyList<Expression> constructorArguments=[];
            if(Take("("))constructorArguments=ParseCallArgumentsAfterOpen();
            return new NewInstanceStatement(declaredType,variableName,arrayDepth,type.Line,isZap,constructorArguments);
        }
        if(Current.Kind==TokenKind.Name&&Peek(1).Kind==TokenKind.Name&&Peek(2).Text=="("&&ResolveTypeName(Current.Text,Current.Line) is null)
        {
            // Legacy inferred object/array declarations have the shape
            // `Mois BOITEAPINGOUINS(...)`.
            var variable=Next();var initializerName=Next();declaredVariables.Add(variable.Text);string variableName=DeclareBlockVariable(variable.Text);
            var args=ParseCallArguments();args=args.Concat(ParseImplicitCallArguments()).ToArray();
            return new VariableDeclarationStatement(variableName,"pingouin",new CallExpression(initializerName.Text,args,initializerName.Line),variable.Line);
        }
        if(IsName("GOTOMODULE"))
        {
            var keyword=Next();RequireGuru(2,keyword);var module=Need(TokenKind.Name,"module name");
            if(module.Text=="tortue")externalTypeNames.UnionWith(["Fenetre","Tortue"]);
            if(Current.Kind is not (TokenKind.NewLine or TokenKind.End))throw Error("unexpected tokens after GOTOMODULE",Current);
            return new LoadModuleStatement(module.Text,keyword.Line);
        }
        if (Current.Kind == TokenKind.Name && !(Peek(1).Text=="@"&&IsSecondaryStackOperator(Peek(2).Text)) && (Peek(1).Kind == TokenKind.Operator && Peek(1).Text is "=" or "==" or "=+" or "=-" or "*=" or ":=" or "<" or "@" or "%" or "["))
        {
            var start=Next();var knownType=ResolveTypeName(start.Text,start.Line);bool declaresAnonymous=Current.Text=="="&&(Peek(1).Text=="troupeau"||Peek(1).Text=="pingouin");if(constants.ContainsKey(start.Text)&&Current.Text is "=" or "=+" or "=-" or "*=" or ":=")throw Error($"cannot assign to constant {start.Text}",start);if(knownType is null&&!declaresAnonymous)CheckVariable(start);Expression target=knownType is not null?new TypeExpression(knownType,start.Line):new VariableExpression(ResolveBlockVariable(start.Text),start.Line);
            while(true)
            {
                if(Take("<")){var index=ParseExpression();Need(">");target=new ArrayIndexExpression(target,index,start.Line);}
                else if(Take("[")){var key=ParseExpression();Need("]");target=new ArrayIndexExpression(target,key,start.Line);}
                else if(Take("@")||Take("%")){var member=Need(TokenKind.Name,"pingouin name after member operator");target=new MemberExpression(target,member.Text,start.Line);}
                else break;
            }
            if(Current.Text=="("&&target is MemberExpression method)
            {
                Next();var call=new MethodCallExpression(method.Target,method.Member,ParseCallArgumentsAfterOpen(),start.Line);
                call=call with { Arguments=call.Arguments.Concat(ParseImplicitCallArguments()).ToArray() };
                return new ExpressionStatement(call,start.Line);
            }
            if(Current.Kind!=TokenKind.Operator||Current.Text is not ("=" or "==" or "=+" or "=-" or "*=" or ":=")) throw Error("expected assignment operator");
            string op=Next().Text;
            if(op=="="&&target is VariableExpression anonymousTarget&&(IsName("troupeau")||IsName("pingouin")))
            { declaredVariables.Add(start.Text);return ParseAnonymousTroupeau(new VariableExpression(DeclareBlockVariable(start.Text),start.Line)); }
            Expression value=ParseExpression();
            if(value is CallExpression valueCall&&CanStartExpression(Current))value=valueCall with{Arguments=valueCall.Arguments.Concat(ParseImplicitCallArguments()).ToArray()};
            else if(value is UserCallExpression userCall&&CanStartExpression(Current))value=userCall with{Arguments=userCall.Arguments.Concat(ParseImplicitCallArguments()).ToArray()};
            else if(CanStartExpression(Current)||IsBinaryOperator(Current))
            {
                var operations=new List<Expression?>{value};
                while(Current.Kind is not (TokenKind.NewLine or TokenKind.End)&&Current.Text!="/")
                {
                    if(IsBinaryOperator(Current)){var postfix=Next();operations.Add(new StackOperatorExpression(postfix.Text,postfix.Line));}
                    else if(CanStartExpression(Current))operations.Add(ParseExpression(100));
                    else throw Error($"unexpected token {Current.Text}");
                }
                value=new StackProgramExpression(operations,start.Line);
            }
            return new AssignmentStatement(target,op,value,start.Line);
        }
        if (Current.Kind == TokenKind.Name && Peek(1).Text=="("&&Current.Text is not ("GOTOGOTO" or "GOTOCHEPA"))
        {
            var t=Next();var arguments=ParseCallArguments().ToList();
            arguments.AddRange(ParseImplicitCallArguments());
            return new CallStatement(t.Text,arguments,t.Line);
        }
        if(Current.Kind==TokenKind.Name&&Peek(1).Text=="@"&&!IsSecondaryStackOperator(Peek(2).Text))
        {
            var line=Current.Line;var expression=ParseExpression();
            if(Current.Kind is not (TokenKind.NewLine or TokenKind.End))throw Error($"unexpected token {Current.Text}");
            return new ExpressionStatement(expression,line);
        }
        if(Current.Text=="%")
        {
            var line=Current.Line;var expression=ParseExpression();
            if(expression is UserCallExpression userCall)
                expression=userCall with { Arguments=userCall.Arguments.Concat(ParseImplicitCallArguments()).ToArray() };
            if(Current.Kind is not (TokenKind.NewLine or TokenKind.End))throw Error($"unexpected token {Current.Text}");
            return new ExpressionStatement(expression,line);
        }
        if(CanStartExpression(Current))
        {
            var line=Current.Line;var expression=ParseExpression();
            if(CanStartExpression(Current))
            {
                var operations=new List<Expression?>{expression};
                while(CanStartExpression(Current))operations.Add(ParseExpression());
                expression=new StackProgramExpression(operations,line);
            }
            if(Current.Kind is not (TokenKind.NewLine or TokenKind.End))throw Error($"unexpected token {Current.Text}");
            return new ExpressionStatement(expression,line);
        }
        throw Error("expected assignment, function call, label or control instruction");
    }

    private Statement ParseAnonymousTroupeau(VariableExpression target)
    {
        var properties=new List<string>();
        if(IsName("troupeau"))
        {
            Next();
            if(!Take(TokenKind.NewLine)&&Current.Kind!=TokenKind.End)throw Error("expected end of line after troupeau");
            while(Current.Kind!=TokenKind.End&&!IsName("fintroupeau"))
            {
                if(Take(TokenKind.NewLine))continue;
                if(IsName("fintroupeau"))break;
                if(!IsName("pingouin"))throw Error("expected pingouin property or fintroupeau");
                Next();var property=Need(TokenKind.Name,"property name after pingouin");properties.Add(property.Text);
                if(!Take(TokenKind.NewLine)&&Current.Kind!=TokenKind.End&&!IsName("fintroupeau"))throw Error("expected end of line after property declaration");
            }
            if(!IsName("fintroupeau"))throw Error("troupeau has no matching fintroupeau");
            Next();
        }
        else
        {
            while(true)
            {
                if(!IsName("pingouin"))throw Error("expected pingouin property");Next();properties.Add(Need(TokenKind.Name,"property name after pingouin").Text);
                if(!IsName("avec"))break;
                Next();
            }
        }
        if(properties.Count==0)throw Error("anonymous troupeau must declare at least one pingouin");
        if(properties.Distinct(StringComparer.Ordinal).Count()!=properties.Count)throw Error("duplicate pingouin name in anonymous troupeau");
        return new AnonymousTroupeauStatement(target.Name,properties,target.Line);
    }

    private Statement ParseConstantDeclaration()
    {
        var keyword=Next();var name=Need(TokenKind.Name,$"constant name after {keyword.Text}");
        if(constants.ContainsKey(name.Text)||declaredVariables.Contains(name.Text))throw Error($"constant {name.Text} is already declared",name);
        Need("=");var expression=ParseExpression();
        if(Current.Kind is not (TokenKind.NewLine or TokenKind.End))throw Error("unexpected tokens after bush constant expression",Current);
        if(!TryEvaluateIntegerConstant(expression,out int integerValue))throw Error("bush constants require a compile-time integer expression",name);
        double numericValue=integerValue;
        constants.Add(name.Text,numericValue);numericConstants[name.Text]=integerValue.ToString(CultureInfo.InvariantCulture);declaredVariables.Add(name.Text);
        return new EmptyStatement(keyword.Line);
    }

    private Statement ParseTypeUnionDeclaration()
    {
        var name=Next();Need("=");var leftToken=Need(TokenKind.Name,"first type in type composition");
        bool isClassComposition=IsName("et");if(!IsName("ou")&&!isClassComposition)throw Error("expected `ou` or `et` between types");Next();var rightToken=Need(TokenKind.Name,"second type in type composition");
        string? leftType=ResolveTypeName(leftToken.Text,leftToken.Line),rightType=ResolveTypeName(rightToken.Text,rightToken.Line);
        if(leftType is null)throw Error($"unknown type {leftToken.Text} in type composition",leftToken);
        if(rightType is null)throw Error($"unknown type {rightToken.Text} in type composition",rightToken);
        string namespaceName=namespaceForLine(name.Line);string qualifiedName=string.IsNullOrEmpty(namespaceName)?name.Text:$"{namespaceName}.{name.Text}";
        if(interfaceDefinitions.ContainsKey(qualifiedName)||recordDefinitions.ContainsKey(qualifiedName)||externalTypeNames.Contains(qualifiedName))throw Error($"duplicate type {qualifiedName}",name);
        if(Current.Kind is not (TokenKind.NewLine or TokenKind.End))throw Error("unexpected tokens after type composition",Current);
        if(isClassComposition)
        {
            if(interfaceDefinitions.ContainsKey(leftType))throw Error($"cannot compose class {name.Text}: {leftToken.Text} is an interface",leftToken);
            if(interfaceDefinitions.ContainsKey(rightType))throw Error($"cannot compose class {name.Text}: {rightToken.Text} is an interface",rightToken);
            if(!recordDefinitions.TryGetValue(leftType,out var baseType))throw Error($"type {leftToken.Text} must be a declared troupeau class for `et` composition",leftToken);
            if(!recordDefinitions.TryGetValue(rightType,out var copiedType))throw Error($"type {rightToken.Text} must be a declared troupeau class for `et` composition",rightToken);
            var fields=baseType.Fields.ToList();
            foreach(var field in copiedType.Fields)
            {
                var existing=fields.FirstOrDefault(candidate=>candidate.Name==field.Name);
                if(existing is not null)
                {
                    if(existing.TypeName!=field.TypeName||existing.IsClrType!=field.IsClrType||existing.ArrayDepth!=field.ArrayDepth)
                        throw Error($"conflicting property {field.Name} while composing {leftToken.Text} and {rightToken.Text}",rightToken);
                    continue;
                }
                fields.Add(field);
            }
            var methods=baseType.Methods.Select(method=>method with{LabelName=method.LabelName??$"__method_{leftType}_{method.Name}",DeclaringTypeName=method.DeclaringTypeName??leftType}).ToList();
            foreach(var method in copiedType.Methods)
            {
                var copied=method with{LabelName=method.LabelName??$"__method_{rightType}_{method.Name}",DeclaringTypeName=method.DeclaringTypeName??rightType};
                if(!methods.Any(candidate=>candidate.Name==copied.Name&&candidate.LabelName==copied.LabelName))methods.Add(copied);
            }
            var classDeclaration=new TypeDeclarationStatement(name.Text,fields,methods,baseType.IsGivre||copiedType.IsGivre,baseType.HasBerger,name.Line,leftType,namespaceName);
            recordDefinitions.Add(qualifiedName,classDeclaration);
            if(!recordTypesByShortName.TryGetValue(name.Text,out var classMatches))recordTypesByShortName.Add(name.Text,classMatches=[]);classMatches.Add(qualifiedName);
            return classDeclaration;
        }
        var declaration=new TypeUnionDeclarationStatement(name.Text,leftType,rightType,name.Line,namespaceName);interfaceDefinitions.Add(qualifiedName,declaration);
        if(!recordTypesByShortName.TryGetValue(name.Text,out var matches))recordTypesByShortName.Add(name.Text,matches=[]);matches.Add(qualifiedName);
        return declaration;
    }

    private static bool TryEvaluateIntegerConstant(Expression expression,out int value)
    {
        if(expression is LiteralExpression{Value:double literal,IsIntegerLiteral:true}&&literal>=int.MinValue&&literal<=int.MaxValue)
        { value=(int)literal;return true; }
        if(expression is BinaryExpression binary&&TryEvaluateIntegerConstant(binary.Left,out int left)&&TryEvaluateIntegerConstant(binary.Right,out int right))
        {
            if(binary.Operator is not ("+" or "-" or "MULTIPLICATION" or ":")||binary.Operator==":"&&right==0)
            { value=0;return false; }
            try
            {
                value=binary.Operator switch
                {
                    "+"=>checked(left+right),
                    "-"=>checked(left-right),
                    "MULTIPLICATION"=>checked(left*right),
                    ":"=>left/right,
                    _=>0
                };
                return true;
            }
            catch(OverflowException){ }
        }
        value=0;return false;
    }

    private Statement ParseRecordType()
    {
        var start=Next();bool typeIsGivre=IsName("GIVRE");if(typeIsGivre){RequireGuru(1,Current);Next();}var name=Need(TokenKind.Name,"troupeau name");string namespaceName=namespaceForLine(start.Line);string qualifiedName=string.IsNullOrEmpty(namespaceName)?name.Text:$"{namespaceName}.{name.Text}";
        if(recordDefinitions.ContainsKey(qualifiedName)||interfaceDefinitions.ContainsKey(qualifiedName)||externalTypeNames.Contains(qualifiedName))throw Error($"duplicate troupeau type {qualifiedName}",name);
        var fields=new List<RecordFieldInfo>();var methods=new List<RecordMethodInfo>();var inlineFunctions=new List<FunctionStatement>();bool hasBerger=false;string? baseTypeName=null;
        if(Take(":"))
        {
            var parent=Need(TokenKind.Name,"base troupeau name");baseTypeName=ResolveTypeName(parent.Text,parent.Line);
            if(baseTypeName is null)throw Error($"base troupeau {parent.Text} must be declared first",parent);
            // Copy inherited fields into the flattened runtime layout.
            var parentStatement=recordDefinitions[baseTypeName];fields.AddRange(parentStatement.Fields);methods.AddRange(parentStatement.Methods.Select(method=>method with{LabelName=method.LabelName??$"__method_{baseTypeName}_{method.Name}"}));
        }
        if(!Take(TokenKind.NewLine)&&Current.Kind!=TokenKind.End)throw Error("expected end of line after troupeau declaration");
        while(Current.Kind!=TokenKind.End&&!IsName("fintroupeau"))
        {
            if(Take(TokenKind.NewLine))continue;
            if(IsName("berger"))
            {
                var berger=Next();hasBerger=true;
                if(Take(":"))
                {
                    if(!IsName("ASV"))throw Error("expected ASV after berger:");Next();var parameters=new List<string>();var parameterTypes=new Dictionary<string,string>(StringComparer.Ordinal);if(Take("(")){while(Current.Text!=")"){if(Current.Kind is TokenKind.NewLine or TokenKind.End)throw Error("unterminated inline berger parameter list",berger);var parameter=ParseParameter();parameters.Add(parameter.Name);if(parameter.TypeName is not null)parameterTypes[parameter.Name]=parameter.TypeName;if(!Take(",")&&Current.Text!=")"&&Current.Kind!=TokenKind.Name)throw Error("expected another parameter or )");}Need(")");}Take(TokenKind.NewLine);
                    recordDefinitions[qualifiedName]=new TypeDeclarationStatement(name.Text,fields.ToArray(),methods.ToArray(),typeIsGivre,true,start.Line,baseTypeName,namespaceName);
                    inlineFunctions.Add(ParseInlineTypeFunction(qualifiedName,"0"+qualifiedName,parameters,"APLUS",typeIsGivre,berger.Line,parameterTypes));
                }
                else Take(TokenKind.NewLine);
                continue;
            }
            if(IsName("machineapingouin"))
            {
                var machine=Next();Need(":");if(!IsName("ASV"))throw Error("expected ASV after machineapingouin:");Next();Need("(");var parameters=new List<string>();var parameterTypes=new Dictionary<string,string>(StringComparer.Ordinal);
                while(Current.Text!=")")
                {
                    if(Current.Kind is TokenKind.NewLine or TokenKind.End)throw Error("unterminated inline machine parameter list",machine);
                    var parameter=ParseParameter();parameters.Add(parameter.Name);if(parameter.TypeName is not null)parameterTypes[parameter.Name]=parameter.TypeName;
                    if(!Take(",")&&Current.Text!=")"&&Current.Kind!=TokenKind.Name)throw Error("expected another parameter or )");
                }
                Need(")");Take(TokenKind.NewLine);
                recordDefinitions[qualifiedName]=new TypeDeclarationStatement(name.Text,fields.ToArray(),methods.ToArray(),typeIsGivre,hasBerger,start.Line,baseTypeName,namespaceName);
                var inlineFunction=ParseInlineTypeFunction(qualifiedName,machine.Text,parameters,"APLUS",typeIsGivre,machine.Line,parameterTypes);inlineFunctions.Add(inlineFunction);
                methods.Add(new RecordMethodInfo(machine.Text,typeIsGivre,inlineFunction.Name,qualifiedName,ParameterTypes:parameters.Select(parameter=>parameterTypes.GetValueOrDefault(parameter)).ToArray()));
                continue;
            }
            if(IsName("machineapingouins")){RequireGuru(2,Current);Next();bool isGivre=IsName("GIVRE");if(isGivre){RequireGuru(1,Current);Next();}var method=Need(TokenKind.Name,"machine method name");if(IsName("GIVRE")){RequireGuru(1,Current);Next();isGivre=true;}methods.Add(new RecordMethodInfo(method.Text,isGivre,DeclaringTypeName:qualifiedName));if(!Take(TokenKind.NewLine)&&Current.Kind!=TokenKind.End)throw Error("unexpected tokens after machineapingouins");continue;}
            var visibility=PropertyVisibility.Public;
            if(Take(":"))
            {
                if(Take("#"))visibility=PropertyVisibility.Private;
                else if(Take("|"))visibility=PropertyVisibility.Protected;
                else throw Error("expected # for private or | for protected property");
            }
            string? typeName=null;bool isClrType=false;
            if(Current.Kind==TokenKind.Name&&TryReadClrTypeDeclaration(out int clrTypeTokenCount))
            {
                var type=Next();typeName=type.Text;
                for(int i=1;i<clrTypeTokenCount;i+=2){Next();typeName+="."+Next().Text;}
                typeName=ResolveTypeName(typeName,type.Line)??typeName;Need("!");isClrType=true;
            }
            else if(IsName("pingouin")||(Current.Kind==TokenKind.Name&&IsScalarType(Current.Text)&&Peek(1).Kind==TokenKind.Name))Next();
            else if(Current.Kind==TokenKind.Name&&(typeName=ResolveTypeName(Current.Text,Current.Line)) is not null)Next();
            else throw Error("expected pingouin field or previously declared troupeau field");
            bool fieldIsGivre=IsName("GIVRE");if(fieldIsGivre){RequireGuru(1,Current);Next();}
            var field=Need(TokenKind.Name,"pingouin name");if(IsName("GIVRE")){RequireGuru(1,Current);Next();fieldIsGivre=true;}int arrayDepth=0;
            while(Take("<")){Need(">");arrayDepth++;}while(Take("[")){Need("]");arrayDepth++;}
            fields.Add(new RecordFieldInfo(field.Text,typeName,arrayDepth,fieldIsGivre,isClrType,visibility,qualifiedName));
            if(!Take(TokenKind.NewLine)&&Current.Kind!=TokenKind.End)throw Error("unexpected tokens after field declaration");
        }
        if(!IsName("fintroupeau"))throw Error("troupeau has no matching fintroupeau",start);Next();
        if(fields.Select(f=>f.Name).Distinct(StringComparer.Ordinal).Count()!=fields.Count)throw Error("duplicate pingouin name in troupeau",name);
        var declaration=new TypeDeclarationStatement(name.Text,fields,methods,typeIsGivre,hasBerger,start.Line,baseTypeName,namespaceName,inlineFunctions);recordDefinitions[qualifiedName]=declaration;
        if(!recordTypesByShortName.TryGetValue(name.Text,out var matches))recordTypesByShortName.Add(name.Text,matches=[]);matches.Add(qualifiedName);return declaration;
    }

    private FunctionStatement ParseInlineTypeFunction(string typeName,string methodName,IReadOnlyList<string> parameters,string terminator,bool isGivre,int line,IReadOnlyDictionary<string,string>? parameterTypes=null)
    {
        var previousVariables=new HashSet<string>(declaredVariables,StringComparer.Ordinal);
        foreach(var parameter in parameters)declaredVariables.Add(parameter);
        string? previousFunction=currentFunctionName;string? previousThisType=currentFunctionThisType;
        string callableName=methodName;string label=UniqueFunctionLabel(MethodLabel(typeName,methodName));currentFunctionName=label;currentFunctionThisType=typeName;
        var body=ParseUntil(terminator);
        if(!IsName(terminator))throw Error($"inline {methodName} has no matching {terminator}");
        Next();
        currentFunctionName=previousFunction;currentFunctionThisType=previousThisType;
        declaredVariables.Clear();declaredVariables.UnionWith(previousVariables);
        return new FunctionStatement(label,parameters,typeName,isGivre,body,line,parameterTypes,callableName);
    }

    private Statement ParseConditionalJump(bool whenZero)
    {
        var keyword=Next();RequireGuru(1,keyword);
        // Both documented forms occur in the examples: expression then %label,
        // and %label then expression. The latter is the legacy compact form.
        if(Current.Text=="%")
        {
            Next();bool local=Take("%");var label=Need(TokenKind.Name,"label name");
            if(local&&currentFunctionName is null)throw Error("local label is only valid inside an ASV function",label);
            return new ConditionalJumpStatement(ParseExpression(),local?LocalLabel(currentFunctionName!,label.Text):label.Text,keyword.Line,whenZero);
        }
        var condition=ParseExpression();Need("%");bool isLocal=Take("%");var target=Need(TokenKind.Name,"label name");
        if(isLocal&&currentFunctionName is null)throw Error("local label is only valid inside an ASV function",target);
        return new ConditionalJumpStatement(condition,isLocal?LocalLabel(currentFunctionName!,target.Text):target.Text,keyword.Line,whenZero);
    }

    private FunctionStatement ParseFunction()
    {
        var label=Next();Need(":");
        if(!IsName("ASV"))throw Error("expected ASV after function label");Next();
        var parameters=new List<string>();var parameterTypes=new Dictionary<string,string>(StringComparer.Ordinal);
        bool hasParameterList=Take("(");
        if(hasParameterList)while(Current.Text!=")")
        {
            if(Current.Kind==TokenKind.NewLine||Current.Kind==TokenKind.End)throw Error("unterminated function parameter list",label);
            if(Current.Kind==TokenKind.Name){var parameter=ParseParameter();parameters.Add(parameter.Name);if(parameter.TypeName is not null)parameterTypes[parameter.Name]=parameter.TypeName;}else throw Error("expected parameter name",Current);
            if(!Take(",")&&Current.Text!=")"&&Current.Kind!=TokenKind.Name)throw Error("expected parameter separator");
        }
        if(hasParameterList)Need(")");
        foreach(var parameter in parameters)declaredVariables.Add(parameter);
        string? thisType=null;
        if(Take(":")){var type=Need(TokenKind.Name,"troupeau type after ASV parameter list");thisType=ResolveTypeName(type.Text,type.Line);if(thisType is null)throw Error($"unknown this troupeau type {type.Text}",type);}
        while(Current.Kind is not (TokenKind.NewLine or TokenKind.End))Next();Take(TokenKind.NewLine);
        string? enclosingFunction=currentFunctionName;string? enclosingThisType=currentFunctionThisType;
        string shortTypeName=thisType?.Split('.').Last()??"";
        bool isConstructorLabel=thisType is not null&&(label.Text=="0"||label.Text=="0"+shortTypeName);
        string methodName=isConstructorLabel?"0"+thisType:label.Text;
        string callableName=thisType is null?label.Text:methodName;
        string baseFunctionName=thisType is null?label.Text:MethodLabel(thisType,methodName);
        string functionName=UniqueFunctionLabel(baseFunctionName);currentFunctionName=functionName;currentFunctionThisType=thisType;
        var body=ParseUntil("APLUS");if(!IsName("APLUS"))throw Error("function has no matching APLUS",label);Next();currentFunctionName=enclosingFunction;currentFunctionThisType=enclosingThisType;
        // The documented constructor label is `0:ASV:Type`; internally give
        // each type a distinct linker name while preserving that source form.
        bool isGivre=thisType is not null&&recordDefinitions.TryGetValue(thisType,out var typeInfo)&&(typeInfo.IsGivre||typeInfo.Methods.Any(method=>method.Name==label.Text&&method.IsGivre));
        return new FunctionStatement(functionName,parameters,thisType,isGivre,body,label.Line,parameterTypes,callableName);
    }

    private string UniqueFunctionLabel(string baseName)
    {
        int ordinal=functionLabelCounts.GetValueOrDefault(baseName);functionLabelCounts[baseName]=ordinal+1;
        return ordinal==0?baseName:$"{baseName}__overload_{ordinal+1}";
    }

    private (string Name,string? TypeName) ParseParameter()
    {
        var name=Need(TokenKind.Name,"parameter name");
        if(!IsName("zap"))return(name.Text,null);
        Next();var type=Need(TokenKind.Name,"parameter type after zap");string rawType=type.Text;
        while(Take("."))rawType+="."+Need(TokenKind.Name,"qualified parameter type").Text;
        bool isClr=Take("!");
        string typeName=ResolveTypeName(rawType,type.Line)??(IsScalarType(rawType)?rawType:rawType);
        if(isClr)typeName=ResolveTypeName(rawType,type.Line)??rawType;
        return(name.Text,typeName);
    }

    private Statement ParseSwitch()
    {
        var start=Next(); var selector=ParseExpression();
        if(!Take(TokenKind.NewLine)&&Current.Kind!=TokenKind.End)throw Error("expected end of line after GOTOMULTIPLE");
        var cases=new List<SwitchCase>();
        while(Current.Kind!=TokenKind.End&&!IsName("FINGOTOMULTIPLE"))
        {
            if(Take(TokenKind.NewLine))continue;
            if(Current.Kind!=TokenKind.CaseMarker)throw Error("expected ?value? case label in GOTOMULTIPLE");
            var marker=Next();Take(TokenKind.NewLine);
            var body=new List<Statement>();
            while(Current.Kind!=TokenKind.End&&Current.Kind!=TokenKind.CaseMarker&&!IsName("FINGOTOMULTIPLE"))
            {
                if(Take(TokenKind.NewLine))continue;
                body.Add(ParseStatement());
                if(Take("/"))continue;
                if(Current.Kind is not (TokenKind.NewLine or TokenKind.End))throw Error($"unexpected token {Current.Text}");
                Take(TokenKind.NewLine);
            }
            string value=marker.Text.Trim();
            if(value.StartsWith("*(",StringComparison.Ordinal)&&value.EndsWith(')'))value=value[2..^1];
            else if(value.StartsWith("*`",StringComparison.Ordinal)&&value.Length>=4&&value[3]=='\'')value=((int)value[2]).ToString(CultureInfo.InvariantCulture);
            else if(value is ";n" or ";r" or ";t" or ";0" or ";n enentier" or ";r enentier" or ";t enentier" or ";0 enentier")value=((int)(value[1] switch{'n'=>'\n','r'=>'\r','t'=>'\t',_=>'\0'})).ToString(CultureInfo.InvariantCulture);
            else if(value.StartsWith('&'))value=value[1..] switch{"TOUCHEBAS"=>"-80","TOUCHEHAUT"=>"-72","TOUCHEGAUCHE"=>"-75","TOUCHEDROITE"=>"-77","TOUCHEECHAP"=>"27",_=>numericConstants.TryGetValue(value[1..],out var number)?number:throw Error($"unknown GOTOMULTIPLE constant {value}",marker)};
            cases.Add(new SwitchCase(value is "default" or "défaut"?null:value,body));
        }
        if(!IsName("FINGOTOMULTIPLE"))throw Error("GOTOMULTIPLE has no matching FINGOTOMULTIPLE",start);
        Next();return new SwitchStatement(selector,cases,start.Line);
    }

    private Statement ParseTypeSwitch()
    {
        var start=Next();var variable=Need(TokenKind.Name,"variable name after GOTOZAPMULTIPLE");CheckVariable(variable);
        if(!Take(TokenKind.NewLine)&&Current.Kind!=TokenKind.End)throw Error("expected end of line after GOTOZAPMULTIPLE",Current);
        var cases=new List<TypeSwitchCase>();var seenTypes=new HashSet<(string,bool)>();bool hasDefault=false;
        while(Current.Kind!=TokenKind.End&&!IsName("FINGOTOZAPMULTIPLE"))
        {
            if(Take(TokenKind.NewLine))continue;
            if(Current.Kind!=TokenKind.CaseMarker)throw Error("expected ?Type? or ?défaut? case label in GOTOZAPMULTIPLE");
            var marker=Next();Take(TokenKind.NewLine);string label=marker.Text.Trim();bool isDefault=label is "default" or "défaut";
            string? typeName=null;bool isClrType=false;
            if(isDefault)
            {
                if(hasDefault)throw Error("GOTOZAPMULTIPLE can only have one default case",marker);hasDefault=true;
            }
            else
            {
                isClrType=label.EndsWith('!');if(isClrType)label=label[..^1];
                typeName=ResolveTypeName(label,marker.Line)??throw Error($"unknown type {label} in GOTOZAPMULTIPLE",marker);
                if(!seenTypes.Add((typeName,isClrType)))throw Error($"duplicate type case {label}",marker);
            }
            var body=new List<Statement>();
            while(Current.Kind!=TokenKind.End&&Current.Kind!=TokenKind.CaseMarker&&!IsName("FINGOTOZAPMULTIPLE"))
            {
                if(Take(TokenKind.NewLine))continue;
                body.Add(ParseStatement());if(Take("/"))continue;
                if(Current.Kind is not (TokenKind.NewLine or TokenKind.End))throw Error($"unexpected token {Current.Text}");
                Take(TokenKind.NewLine);
            }
            cases.Add(new TypeSwitchCase(typeName,isClrType,body));
        }
        if(!IsName("FINGOTOZAPMULTIPLE"))throw Error("GOTOZAPMULTIPLE has no matching FINGOTOZAPMULTIPLE",start);
        Next();return new TypeSwitchStatement(ResolveBlockVariable(variable.Text),cases,start.Line);
    }

    private Statement ParseIf()
    {
        var start=Next(); var condition=ParseExpression();
        // GOTO++ also has a compact one-line form: AUTOGOTOZ condition { / statement.
        // The braces delimit the condition and the slash introduces its body.
        if(Take("{"))
        {
            if(Take("/"))
            {
                var inlineBody=new List<Statement>();
                while(Current.Kind is not (TokenKind.NewLine or TokenKind.End)&&!IsName("ACAC"))inlineBody.Add(ParseStatement());
                var inlineElse=parsingElseIfBranch?[]:ParseInlineElseBody();return new IfStatement(condition,inlineBody,inlineElse,start.Line);
            }
            // A brace without slash starts the usual multiline form.
        }
        else if(Take("/"))
        {
            var inlineBody=new List<Statement>();
            while(Current.Kind is not (TokenKind.NewLine or TokenKind.End)&&!IsName("ACAC"))inlineBody.Add(ParseStatement());
            var inlineElse=parsingElseIfBranch?[]:ParseInlineElseBody();return new IfStatement(condition,inlineBody,inlineElse,start.Line);
        }
        if(!Take(TokenKind.NewLine) && Current.Kind!=TokenKind.End) throw Error($"expected end of line after AUTOGOTOZ condition, found {Current.Text}");
        var thenBody=ParseUntilEither("AC","ACAC");
        if(!IsName("AC")&&!IsName("ACAC")) throw Error("AUTOGOTOZ has no matching AC",start);
        if(IsName("AC"))Next();if(Current.Kind==TokenKind.NewLine&&Peek(1).Kind==TokenKind.Name&&Peek(1).Text=="ACAC")Take(TokenKind.NewLine); var elseBody=new List<Statement>();
        if(IsName("ACAC"))
        {
            if(Peek(1).Text=="/")elseBody=ParseInlineElseIfChain();
            else
            {
                Next();Take(TokenKind.NewLine);elseBody=ParseUntil("AC");
                if(!IsName("AC"))throw Error("ACAC has no matching AC",start);Next();
            }
        }
        return new IfStatement(condition,thenBody,elseBody,start.Line);
    }

    private Statement ParseTypeTest()
    {
        var start=Next();var typeToken=Need(TokenKind.Name,"type name after GOTOZAP");string typeName=typeToken.Text;
        while(Current.Text=="."&&Peek(1).Kind==TokenKind.Name){Next();typeName+="."+Next().Text;}
        bool isClrType=Take("!");
        typeName=ResolveTypeName(typeName,typeToken.Line)??throw Error($"unknown type {typeName}",typeToken);
        var variable=Need(TokenKind.Name,"variable name after GOTOZAP type");CheckVariable(variable);
        if(!Take(TokenKind.NewLine)&&Current.Kind!=TokenKind.End)throw Error("expected end of line after GOTOZAP",Current);
        var body=ParseUntil("PAZ");if(!IsName("PAZ"))throw Error("GOTOZAP has no matching PAZ",start);Next();
        return new TypeTestStatement(typeName,ResolveBlockVariable(variable.Text),isClrType,body,start.Line);
    }

    private List<Statement> ParseInlineElseBody()
    {
        var body=new List<Statement>();if(!IsName("ACAC"))return body;Next();
        if(!Take("/"))throw Error("expected / after inline ACAC");
        while(Current.Kind is not (TokenKind.NewLine or TokenKind.End))body.Add(ParseStatement());
        return body;
    }

    private List<Statement> ParseInlineElseIfChain()
    {
        if(!IsName("ACAC"))return [];Next();Need("/");var statements=new List<Statement>();
        bool previous=parsingElseIfBranch;parsingElseIfBranch=true;
        while(Current.Kind is not (TokenKind.NewLine or TokenKind.End)&&!IsName("ACAC"))statements.Add(ParseStatement());
        parsingElseIfBranch=previous;
        if(Current.Kind==TokenKind.NewLine&&Peek(1).Text=="ACAC")Take(TokenKind.NewLine);
        if(IsName("ACAC"))
        {
            var tail=ParseInlineElseIfChain();int nested=statements.FindLastIndex(statement=>statement is IfStatement);
            if(nested>=0&&statements[nested] is IfStatement conditional)statements[nested]=conditional with{ElseBody=tail};
            else statements.AddRange(tail);
        }
        return statements;
    }

    private bool TryAttachElseContinuation(List<Statement> body)
    {
        if(!IsName("ACAC"))return false;
        List<Statement> continuation;
        if(Peek(1).Text=="/")continuation=ParseInlineElseIfChain();
        else
        {
            Next();Take(TokenKind.NewLine);continuation=ParseUntil("AC");
            if(!IsName("AC"))throw Error("ACAC has no matching AC",Current);Next();
        }
        int index=body.FindLastIndex(statement=>statement is IfStatement);
        if(index>=0&&body[index] is IfStatement conditional)
            body[index]=conditional with{ElseBody=conditional.ElseBody.Concat(continuation).ToArray()};
        else body.AddRange(continuation);
        return true;
    }

    private List<Statement> ParseUntil(string terminator)
    {
        var body=new List<Statement>();
        while(Current.Kind!=TokenKind.End&&!IsName(terminator))
        {
            if(Take(TokenKind.NewLine))continue;
            if(TryAttachElseContinuation(body))continue;
            body.Add(ParseStatement());
            if(IsName(terminator))continue;
            if(Take("/"))continue;
            if(Current.Kind is not (TokenKind.NewLine or TokenKind.End))throw Error($"unexpected token {Current.Text}");
            Take(TokenKind.NewLine);
        }
        return body;
    }

    private List<Statement> ParseUntilEither(string first,string second)
    {
        var body=new List<Statement>();
        while(Current.Kind!=TokenKind.End&&!IsName(first)&&!IsName(second))
        {
            if(Take(TokenKind.NewLine))continue;
            body.Add(ParseStatement());
            if(Take("/"))continue;
            if(Current.Kind is not (TokenKind.NewLine or TokenKind.End))throw Error($"unexpected token {Current.Text}");
            Take(TokenKind.NewLine);
        }
        return body;
    }

    private Statement ParseWhile()
    {
        var start=Next(); var condition=ParseExpression();
        if(!Take(TokenKind.NewLine) && Current.Kind!=TokenKind.End) throw Error("expected end of line after TantQue condition");
        var body=new List<Statement>();
        while(Current.Kind!=TokenKind.End && !IsName("FinTantQue"))
        {
            if(Take(TokenKind.NewLine)) continue;
            if(TryAttachElseContinuation(body))continue;
            body.Add(ParseStatement());
            if(Current.Kind is not (TokenKind.NewLine or TokenKind.End)) throw Error($"unexpected token {Current.Text}");
            Take(TokenKind.NewLine);
        }
        if(!IsName("FinTantQue")) throw Error("TantQue has no matching FinTantQue",start);
        Next(); return new WhileStatement(condition,body,start.Line);
    }

    private Statement ParseForEach()
    {
        var start=Next();
        var elementType=Need(TokenKind.Name,"element type after PouCharque");
        var variable=Need(TokenKind.Name,"iteration variable after element type");
        declaredVariables.Add(variable.Text);declaredVariables.Add("indice");declaredVariables.Add("tableau");
        var collection=ParseExpression();
        if(Take("/"))return new ForEachStatement(variable.Text,collection,[ParseStatement()],start.Line);
        var body=new List<Statement>();
        while(Current.Kind!=TokenKind.End&&!IsName("FinTantQue"))
        {
            if(Take(TokenKind.NewLine))continue;
            if(TryAttachElseContinuation(body))continue;
            body.Add(ParseStatement());
            if(Current.Kind is not (TokenKind.NewLine or TokenKind.End))throw Error($"unexpected token {Current.Text}");
            Take(TokenKind.NewLine);
        }
        if(!IsName("FinTantQue"))throw Error("PouCharque has no matching FinTantQue",start);
        Next();return new ForEachStatement(variable.Text,collection,body,start.Line);
    }

    private Statement ParseFor()
    {
        var start=Next();
        if(Current.Kind==TokenKind.Name&&IsScalarType(Current.Text)&&Peek(1).Kind==TokenKind.Name){Next();declaredVariables.Add(Peek(0).Text);} // Scalar type marker, e.g. `entier i`.
        var initializer=ParseStatement();Need("/");
        var condition=ParseExpression();Need("/");
        var step=ParseStatement();
        Take("/");Take(TokenKind.NewLine); // A trailing /^ continuation may put the first body statement directly after the header.
        var body=new List<Statement>();
        while(Current.Kind!=TokenKind.End&&!IsName("faiblard")&&!IsName("APLUS"))
        {
            if(Take(TokenKind.NewLine))continue;
            body.Add(ParseStatement());
            if(Current.Kind is not (TokenKind.NewLine or TokenKind.End))throw Error($"unexpected token {Current.Text}");
            Take(TokenKind.NewLine);
        }
        if(IsName("faiblard"))Next();else if(!IsName("APLUS"))throw Error("costaud has no matching faiblard",start);
        return new ForStatement(initializer,condition,step,body,start.Line);
    }

    private IReadOnlyList<Expression> ParseCallArguments()
    {
        Need("(");return ParseCallArgumentsAfterOpen();
    }
    private IReadOnlyList<Expression> ParseCallArgumentsAfterOpen()
    {
        var args=new List<Expression>();
        if (!(Current.Kind==TokenKind.Operator&&Take(")")))
        {
            while(true)
            {
                args.Add(ParseExpression());
                if(Current.Kind==TokenKind.Operator&&Current.Text is "," or "$" ){Next();continue;}
                if(Current.Kind==TokenKind.Operator&&Current.Text==")") break;
                if(CanStartExpression(Current)) continue; // GOTO++ permits whitespace-separated parameters.
                throw Error($"expected another parameter or ) but found {Current.Text}");
            }
            Need(")");
        }
        return args;
    }
    // Calls have a lower priority than operators in the legacy compiler. Any
    // values following name() therefore remain arguments to that call.
    private IReadOnlyList<Expression> ParseImplicitCallArguments()
    {
        var values=new List<Expression>();var operators=new List<Token>();
        while(Current.Kind is not (TokenKind.NewLine or TokenKind.End)&&Current.Text!="/")
        {
            if(Current.Kind==TokenKind.Operator&&Current.Text is "," or "$"){Next();continue;}
            if(IsBinaryOperator(Current)){operators.Add(Next());continue;}
            if(!CanStartExpression(Current))throw Error($"unexpected token {Current.Text}");
            values.Add(ParseExpression(100));
        }
        foreach(var op in operators)
        {
            if(values.Count<2)throw Error($"operator {op.Text} has too few call parameters",op);
            var right=values[^1];var left=values[^2];values.RemoveRange(values.Count-2,2);
            values.Add(new BinaryExpression(op.Text,left,right,op.Line));
        }
        return values;
    }
    private static bool CanStartExpression(Token token)=>token.Kind is TokenKind.Integer or TokenKind.Decimal or TokenKind.Character or TokenKind.String or TokenKind.Regex or TokenKind.Name || token.Kind==TokenKind.Operator&&token.Text is "&" or "-" or "(" or "}" or "@" or "%";

    private Expression ParseExpression(int minimumBindingPower=0)
    {
        var token=Next(); Expression left=token.Kind switch
        {
            TokenKind.Integer => new LiteralExpression(double.Parse(token.Text[2..^1],CultureInfo.InvariantCulture),token.Line,true),
            TokenKind.Decimal => new LiteralExpression(ParseDecimal(token.Text),token.Line),
            TokenKind.Character => new LiteralExpression(new CharacterValue(token.Text[0]),token.Line),
            TokenKind.String => new LiteralExpression(token.Text,token.Line),
            TokenKind.Regex => RegexLiteral(token),
            TokenKind.Name when token.Text=="GOTOUNIVERSPARALLELEouizzz" => ParseSpawnTask(token),
            TokenKind.Name when token.Text=="BEBE" => ParseBebe(token),
            TokenKind.Name when token.Text is "GOTOGOTO" or "GOTOCHEPA"&&Peek(0).Text=="(" => ParseRandomJump(token),
            TokenKind.Name when Peek(0).Text=="(" => new CallExpression(token.Text,ParseCallArguments(),token.Line),
            TokenKind.Name when token.Text=="non" => GuruUnary("non",ParseExpression(90),token,0),
            TokenKind.Name when token.Text=="NPARAMS" => GuruExpression(new ParameterCountExpression(token.Line),token,2),
            TokenKind.Name when token.Text=="dup" => GuruExpression(new DuplicateExpression(token.Line),token,3),
            TokenKind.Name when token.Text=="BEBEPINGOUIN" => GuruExpression(new BabyExpression(token.Line),token,2),
            TokenKind.Name when token.Text=="existe" => GuruUnary(token.Text,ParseExpression(90),token,3),
            TokenKind.Name when token.Text=="estrefvalide" => GuruUnary(token.Text,ParseExpression(90),token,2),
            TokenKind.Name when token.Text=="monpitipingouin" => GuruExpression(new ThisExpression(token.Line),token,2),
            TokenKind.Name when token.Text=="tailleenlongueur" => GuruExpression(new LengthExpression(ParseExpression(90),token.Line),token,2),
            TokenKind.Name when token.Text=="enentier" => GuruUnary("enentier",ParseExpression(90),token,3),
            TokenKind.Name when token.Text=="nimportequoitochances" => GuruUnary("nimportequoitochances",ParseExpression(90),token,3),
            TokenKind.Name when ResolveTypeName(token.Text,token.Line) is string typeName => new TypeExpression(typeName,token.Line),
            TokenKind.Name => Variable(token),
            TokenKind.Operator when token.Text=="&" => ParseReferenceExpression(token),
            TokenKind.Operator when token.Text=="@"&&Peek(0).Text is "-" or ":" => ParseSecondaryStackRead(token),
            TokenKind.Operator when token.Text=="%" => ParseUserCall(token),
            TokenKind.Operator when token.Text=="-" => new UnaryExpression("-",ParseExpression(90),token.Line),
            TokenKind.Operator when token.Text=="~" => new UnaryExpression("~",ParseExpression(90),token.Line),
            TokenKind.Operator when token.Text=="MULTIPLICATION" => new BinaryExpression("MULTIPLICATION",ParseExpression(90),ParseExpression(90),token.Line),
            TokenKind.Operator when token.Text=="(" => ParseParenthesized(")"),
            TokenKind.Operator when token.Text=="}" => ParseParenthesized("{"),
            _ => throw Error($"expected expression, found {token.Text}",token)
        };

        left=ParsePostfix(left);

        while(true)
        {
            if(Take("$"))continue;
            if(minimumBindingPower==0&&IsName("BEBE"))
            {
                var bebe=Next();var construction=ParseBebe(bebe);
                left=construction with{Arguments=construction.Arguments.Count==0?[left]:new[]{left}.Concat(construction.Arguments).ToArray()};
                left=ParsePostfix(left);continue;
            }
            if(minimumBindingPower==0&&CanStartExpression(Current)&&HasBebeBeforeBoundary())
            {
                var leadingArguments=new List<Expression>{left};
                while(!IsName("BEBE")&&CanStartExpression(Current))leadingArguments.Add(ParseExpression(100));
                if(IsName("BEBE"))
                {
                    var construction=ParseBebe(Next());
                    left=construction with{Arguments=leadingArguments.Concat(construction.Arguments).ToArray()};
                    left=ParsePostfix(left);continue;
                }
            }
            if(Current.Text=="@"&&IsSecondaryStackOperator(Peek(1).Text))
            {
                var marker=Next();var operation=Next().Text;bool all=Take("*");
                left=new SecondaryStackTransferExpression("@"+operation+(all?"*":""),left,marker.Line);continue;
            }
            if(IsName("suppr"))
            {
                var drop=Next();var operations=left is StackProgramExpression sequence?sequence.Operations.ToList():new List<Expression?>{left};operations.Add(null);
                if(CanStartExpression(Current))operations.Add(ParseExpression(minimumBindingPower));
                left=new StackProgramExpression(operations,drop.Line);continue;
            }
            if(Current.Kind==TokenKind.Name&&Current.Text is "existe" or "estrefvalide")
            {
                var test=Next();left=new UnaryExpression(test.Text,left,test.Line);continue;
            }
            if(Current.Kind==TokenKind.Name&&Current.Text is "enentier" or "nimportequoitochances")
            {
                var conversion=Next();left=new UnaryExpression(conversion.Text,left,conversion.Line);continue;
            }
            if(IsName("encaractere")){var conversion=Next();left=new UnaryExpression(conversion.Text,left,conversion.Line);continue;}
            if(IsName("tailleenlongueur"))
            {
                var length=Next();RequireGuru(2,length);left=new LengthExpression(left,length.Line);continue;
            }
            if(!IsBinaryOperator(Current)||BindingPower(Current.Text)<minimumBindingPower)break;
            if(Current.Kind==TokenKind.Name&&Current.Text is "eg" or "diff" or "inf" or "sup" or "supeg" or "infeg" or "non" or "et" or "ou")RequireGuru(0,Current);
            if(Current.Kind==TokenKind.Name&&Current.Text=="MULTIPLICATION")RequireGuru(3,Current);
            var op=Next(); int bp=BindingPower(op.Text); var right=ParseExpression(bp+1);
            left=new BinaryExpression(op.Text,left,right,op.Line);
        }
        return left;
    }
    private BebeExpression ParseBebe(Token bebe)
    {
        var type=Need(TokenKind.Name,"troupeau type after BEBE");
        var typeName=ResolveTypeName(type.Text,type.Line)??throw Error($"unknown troupeau type {type.Text} after BEBE",type);
        IReadOnlyList<Expression> arguments=Take("(")?ParseCallArgumentsAfterOpen():[];
        return new BebeExpression(typeName,arguments,bebe.Line);
    }
    private bool HasBebeBeforeBoundary()
    {
        for(int i=position;i<tokens.Count;i++)
        {
            var token=tokens[i];
            if(token.Kind is TokenKind.NewLine or TokenKind.End||token.Text is ")" or "]" or "," or "/")return false;
            if(token.Kind==TokenKind.Name&&token.Text=="BEBE")return true;
        }
        return false;
    }
    private Expression ParseUserCall(Token marker)
    {
        RequireGuru(2,marker);
        bool local=Take("%");var target=Need(TokenKind.Name,"function label after %");
        if(local&&currentFunctionName is null)throw Error("local label reference is only valid inside an ASV function",target);
        string resolvedName=local?LocalLabel(currentFunctionName!,target.Text):ResolveLabelReference(target.Text,marker.Line);
        if(Current.Text=="(")return new UserCallExpression(resolvedName,ParseCallArguments(),marker.Line);
        if(local&&currentFunctionName is null)throw Error("local label reference is only valid inside an ASV function",target);
        return new LabelValueExpression(resolvedName,marker.Line);
    }
    private Expression ParseSecondaryStackRead(Token marker)
    {
        var operation=Next().Text;bool all=Take("*");return new SecondaryStackReadExpression("@"+operation+(all?"*":""),marker.Line);
    }
    private static bool IsSecondaryStackOperator(string text)=>text is "+" or "-" or ":";
    private Expression ParseRandomJump(Token keyword)
    {
        Need("(");bool targetsInside=!Take(")");
        var targets=new List<RandomJumpTarget>();
        while(Current.Kind is not (TokenKind.NewLine or TokenKind.End)&&!(targetsInside&&Current.Text==")"))
        {
            if(Take(","))continue;
            string? label=null;Expression? dynamicTarget=null;
            if(Take("%"))
            {
                bool local=Take("%");var target=Need(TokenKind.Name,"label name after %");
                if(local&&currentFunctionName is null)throw Error("local random-jump target is only valid inside an ASV function",target);
                label=local?LocalLabel(currentFunctionName!,target.Text):target.Text;
            }
            else if(Current.Kind==TokenKind.Integer)
            {
                var target=Next();label=double.Parse(target.Text[2..^1],CultureInfo.InvariantCulture).ToString("0",CultureInfo.InvariantCulture);
            }
            else if(CanStartExpression(Current))dynamicTarget=ParseExpression(100);
            else throw Error("GOTOGOTO targets must be numeric labels, %label references, or label expressions");
            Expression probability;
            if(Current.Kind==TokenKind.Decimal)
            {
                var chance=Next();probability=new LiteralExpression(ParseDecimal(chance.Text)/100d,chance.Line);
            }
            else if(Current.Kind is not (TokenKind.NewLine or TokenKind.End)&&Current.Text!="%")
                probability=ParseExpression();
            else probability=new LiteralExpression(0.9,keyword.Line);
            targets.Add(new RandomJumpTarget(label,dynamicTarget,probability));
        }
        if(targetsInside)Need(")");
        return new RandomJumpExpression(targets,keyword.Text=="GOTOCHEPA",keyword.Line);
    }
    private Expression ParseSpawnTask(Token keyword)
    {
        RequireGuru(2,keyword);
        Need("%");bool local=Take("%");var target=Need(TokenKind.Name,"task label after GOTOUNIVERSPARALLELEouizzz");
        if(local&&currentFunctionName is null)throw Error("local task label is only valid inside an ASV function",target);
        return new SpawnTaskExpression(local?LocalLabel(currentFunctionName!,target.Text):target.Text,keyword.Line);
    }
    private Expression ParseReferenceExpression(Token marker)
    {
        var name=Need(TokenKind.Name,"variable after &");Expression target;
        if(ResolveTypeName(name.Text,marker.Line) is string typeName)target=new TypeExpression(typeName,marker.Line);
        else {CheckVariable(name);target=new VariableExpression(ResolveBlockVariable(name.Text),marker.Line);}
        return new ReferenceExpression(ParsePostfix(target,false),marker.Line);
    }
    private static Expression RegexLiteral(Token token){int separator=token.Text.IndexOf('\0');return new LiteralExpression(new RegexValue(separator<0?token.Text:token.Text[..separator],separator>=0&&token.Text[(separator+1)..].Contains('g')),token.Line);}
    private static double ParseDecimal(string text)=>double.Parse(text[1..].Replace(',','.').Replace('ê','e').Replace('Ê','E'),NumberStyles.Float,CultureInfo.InvariantCulture);
    private string ResolveLabelReference(string name,int line)
    {
        foreach(var declaration in recordDefinitions.Values.Where(type=>type.NamespaceName==namespaceForLine(line)).OrderByDescending(type=>type.Name.Length))
        {
            if(!name.EndsWith(declaration.Name,StringComparison.Ordinal))continue;
            string method=name[..^declaration.Name.Length];
            if(method.Length>0&&method.All(char.IsDigit)){string type=declaration.QualifiedName;return MethodLabel(type,method=="0"?"0"+type:method);}
        }
        return name;
    }
    private string? ResolveTypeName(string name,int line)
    {
        if(externalTypeNames.Contains(name)||recordDefinitions.ContainsKey(name)||interfaceDefinitions.ContainsKey(name))return name;
        string ns=namespaceForLine(line);
        if(!string.IsNullOrEmpty(ns)&&(recordDefinitions.ContainsKey($"{ns}.{name}")||interfaceDefinitions.ContainsKey($"{ns}.{name}")))return $"{ns}.{name}";
        if(!recordTypesByShortName.TryGetValue(name,out var matches)||matches.Count==0)return null;
        if(matches.Count==1)return matches[0];
        throw new Exception($"line {line}: ambiguous troupeau type {name}; use its namespace");
    }
    private Expression ParsePostfix(Expression expression,bool allowDereference=true)
    {
        while(true)
        {
            if(Take("<")){var index=ParseExpression();Need(">");expression=new ArrayIndexExpression(expression,index,expression.Line);}
            else if(Take("[")){var key=ParseExpression();Need("]");expression=new ArrayIndexExpression(expression,key,expression.Line);}
            else if(Current.Text=="@"&&!IsSecondaryStackOperator(Peek(1).Text)){Next();var member=Need(TokenKind.Name,"pingouin name after @");expression=new MemberExpression(expression,member.Text,expression.Line);}
            else if(Take("%")){var member=Need(TokenKind.Name,"pingouin name after %");expression=new MemberExpression(expression,member.Text,expression.Line);}
            else if(allowDereference&&Take("\"")){expression=new UnaryExpression("key",expression,expression.Line);}
            else if(Take("`"))
            {
                if(expression is not TypeExpression type)throw Error("type number operator requires a troupeau type");
                int id=recordDefinitions.Keys.ToList().IndexOf(type.Name)+1;
                if(id==0)throw Error($"unknown troupeau type {type.Name}");
                expression=new LiteralExpression((double)id,expression.Line);
            }
            else if(Take("^^"))
            {
                if(expression is not TypeExpression type||!recordDefinitions.TryGetValue(type.Name,out var declaration))throw Error("^^ requires a declared troupeau type");
                var property=Need(TokenKind.Name,"pingouin name after ^^");int index=-1;
                for(int i=0;i<declaration.Fields.Count;i++)if(declaration.Fields[i].Name==property.Text){index=i;break;}
                if(index<0)throw Error($"unknown pingouin {property.Text} on {type.Name}",property);
                expression=new LiteralExpression((double)index,expression.Line);
            }
            else if(allowDereference&&Take("#")){expression=new UnaryExpression("#",expression,expression.Line);}
            else if(Current.Text=="("&&expression is MemberExpression method){Next();expression=new MethodCallExpression(method.Target,method.Member,ParseCallArgumentsAfterOpen(),method.Line);}
            else break;
        }
        return expression;
    }
    private Expression ParseParenthesized(string closing) { var expression=ParseExpression(); Need(closing); return expression; }
    private string DeclareBlockVariable(string sourceName)
    {
        if(blockVariableScopes.Count==0)return sourceName;
        var scope=blockVariableScopes.Peek();
        if(scope.TryGetValue(sourceName,out var existing))return existing;
        string internalName=$"__gpp_block_{blockScopeNumber++}_{sourceName}";
        scope.Add(sourceName,internalName);
        return internalName;
    }
    private string ResolveBlockVariable(string sourceName)
    {
        foreach(var scope in blockVariableScopes)
            if(scope.TryGetValue(sourceName,out var internalName))return internalName;
        return sourceName;
    }
    private Expression Variable(Token token){if(constants.TryGetValue(token.Text,out double value))return new LiteralExpression(value,token.Line);CheckVariable(token);return new VariableExpression(ResolveBlockVariable(token.Text),token.Line);}
    private void CheckVariable(Token token)
    {
        if(currentFunctionThisType is not null&&recordDefinitions.TryGetValue(currentFunctionThisType,out var type)&&type.Fields.Any(field=>field.Name==token.Text))return;
        if(strictVariables&&!declaredVariables.Contains(token.Text))throw Error($"variable {token.Text} must be declared before use",token);
        if(!strictVariables)declaredVariables.Add(token.Text);
    }
    private static bool IsScalarType(string name)=>name is "entier" or "chaine" or "chances" or "caractere" or "pingouin";
    private static string MethodLabel(string type,string method)=>$"__method_{type}_{method}";
    private void RegisterNumericConstant(string name,Expression? expression)
    {
        if(expression is LiteralExpression{Value:double value})numericConstants[name]=value.ToString("0.################",CultureInfo.InvariantCulture);
    }
    private static string LocalLabel(string function,string name)=>$"__local_{function}_{name}";
    private Expression GuruExpression(Expression expression,Token token,int maxLevel){RequireGuru(maxLevel,token);return expression;}
    private Expression GuruUnary(string op,Expression operand,Token token,int maxLevel){RequireGuru(maxLevel,token);return new UnaryExpression(op,operand,token.Line);}
    private void RequireGuru(int maxLevel,Token token){if(guruLevel>maxLevel)throw Error($"{token.Text} is unavailable at guru level {guruLevel}; maximum is {maxLevel}",token);}
    // The manual specifies that + and - bind more tightly than multiplication and division.
    private static bool IsBinaryOperator(Token token)=>(token.Kind==TokenKind.Operator&&token.Text is "+" or "-" or "++" or "MULTIPLICATION" or ":" or "RESTEDELADIVISIONPAR" or "|*" or "|+" or "|<" or "|>" or "_") || (token.Kind==TokenKind.Name&&token.Text is "inf" or "sup" or "diff" or "eg" or "infeg" or "supeg" or "et" or "ou");
    private static int BindingPower(string op)=>op is "+" or "-" or "++"?80:op is "|<" or "|>" or "_"?70:op is "MULTIPLICATION" or ":" or "RESTEDELADIVISIONPAR"?50:op is "|+"?40:op is "|*"?35:op is "inf" or "sup" or "diff" or "eg" or "infeg" or "supeg"?30:op=="ou"?15:op=="et"?10:-1;
    private bool IsName(string name)=>Current.Kind==TokenKind.Name&&Current.Text==name;
    private bool TryReadClrTypeDeclaration(out int typeTokenCount)
    {
        typeTokenCount=1;int offset=1;
        while(Peek(offset).Text=="."&&Peek(offset+1).Kind==TokenKind.Name){typeTokenCount+=2;offset+=2;}
        return Peek(offset).Text=="!"&&Peek(offset+1).Kind==TokenKind.Name;
    }
    private bool Take(TokenKind kind){if(Current.Kind!=kind)return false;position++;return true;}
    private bool Take(string text){if(Current.Kind!=TokenKind.Operator||Current.Text!=text)return false;position++;return true;}
    private Token Need(string text){if(!Take(text))throw Error($"expected {text}, found {Current.Kind} '{Current.Text}'");return tokens[position-1];}
    private Token Need(TokenKind kind,string description){if(Current.Kind!=kind)throw Error($"expected {description}");return Next();}
    private Exception Error(string message,Token? token=null)=>new($"line {(token??Current).Line}: {message}");
}
