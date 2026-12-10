namespace GotoPP;

/// <summary>
/// Stage 3: resolve declared GOTO++ types and reject statically provable
/// mistakes. Untyped/inferred variables remain dynamic pingouins.
/// </summary>
internal sealed class SemanticAnalyzer
{
    private readonly Dictionary<string, TypeDeclarationStatement> types = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> functionParameterCounts = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> variables = new(StringComparer.Ordinal);
    private readonly Dictionary<StackProgramExpression,string> stackProgramTypes = new();
    private StaticTypeRegistry typeRegistry = new();
    private string? currentThisType;

    public void Analyze(ParsedProgram program, GotoModuleRegistry? modules = null)
    {
        foreach (var statement in program.Statements)
            if (statement is TypeDeclarationStatement declaration)
                types.Add(declaration.QualifiedName, declaration);
            else if (statement is FunctionStatement function)
                functionParameterCounts[function.Name] = function.Parameters.Count;
        typeRegistry = StaticTypeRegistry.FromProgram(program, functionParameterCounts, modules);

        foreach (var statement in program.Statements)
            AnalyzeStatement(statement);
    }

    private void AnalyzeStatement(Statement statement)
    {
        switch (statement)
        {
            case VariableDeclarationStatement declaration:
                AnalyzeExpression(declaration.Initializer);
                // The old inferred declaration form deliberately stays dynamic.
                variables[declaration.Name] = typeRegistry.TryGet(declaration.Type, out var declaredType) && declaredType.Kind is StaticTypeKind.Scalar or StaticTypeKind.GotoRecord
                    ? declaration.Type
                    : "pingouin";
                CheckAssignment(variables[declaration.Name], Infer(declaration.Initializer), declaration.Line, declaration.Name);
                break;
            case AnonymousTroupeauStatement declaration:
                variables[declaration.Name]="pingouin";
                break;
            case NewInstanceStatement instance:
                foreach (var argument in instance.ConstructorArguments ?? []) AnalyzeExpression(argument);
                if(typeRegistry.TryGet(instance.TypeName,out var existingType)&&existingType.Kind is StaticTypeKind.ClrClass or StaticTypeKind.ClrStruct)
                    Fail(instance.Line,$"CLR type {instance.TypeName} must be declared with `!`: {instance.TypeName} ! variable");
                if(typeRegistry.TryGet(instance.TypeName,out existingType)&&existingType.Kind==StaticTypeKind.GotoInterface)
                    Fail(instance.Line,$"interface {instance.TypeName} cannot be instantiated; declare a typed variable with `!`");
                string constructorLabel = $"__method_{instance.TypeName}_0{instance.TypeName}";
                if (instance.ConstructorArguments is { Count: > 0 } arguments &&
                    functionParameterCounts.TryGetValue(constructorLabel, out int constructorParameterCount) &&
                    constructorParameterCount != arguments.Count)
                    Fail(instance.Line, $"constructor {instance.TypeName} expects {constructorParameterCount} argument(s), got {arguments.Count}");
                if (!instance.IsZap && typeRegistry.TryGet(instance.TypeName, out var instanceType) && instanceType.Kind is StaticTypeKind.GotoRecord or StaticTypeKind.ClrClass or StaticTypeKind.ClrStruct) variables[instance.VariableName] = instance.TypeName;
                else if (instance.ArrayDepth > 0) variables[instance.VariableName] = instance.TypeName + "[]";
                else variables[instance.VariableName] = "pingouin";
                break;
            case ClrObjectDeclarationStatement declaration:
                foreach (var argument in declaration.ConstructorArguments) AnalyzeExpression(argument);
                if (!typeRegistry.TryGet(declaration.TypeName, out var clrType))
                    Fail(declaration.Line, $"unknown CLR type {declaration.TypeName}; reference an assembly and register or import its type first");
                if(clrType.Kind==StaticTypeKind.GotoRecord)
                {
                    string gotoConstructor=$"__method_{declaration.TypeName}_0{declaration.TypeName}";
                    if(declaration.ConstructorArguments.Count>0&&functionParameterCounts.TryGetValue(gotoConstructor,out int gotoArity)&&gotoArity!=declaration.ConstructorArguments.Count)
                        Fail(declaration.Line,$"constructor {declaration.TypeName} expects {gotoArity} argument(s), got {declaration.ConstructorArguments.Count}");
                    variables[declaration.VariableName]=declaration.TypeName;break;
                }
                if(clrType.Kind==StaticTypeKind.GotoInterface)
                {
                    if(declaration.ConstructorArguments.Count>0)Fail(declaration.Line,$"interface {declaration.TypeName} cannot have constructor arguments");
                    variables[declaration.VariableName]=declaration.TypeName;break;
                }
                if(clrType.ClrType is null)Fail(declaration.Line,$"unknown CLR type {declaration.TypeName}; reference an assembly and register or import its type first");
                var runtimeType=clrType.ClrType!;
                var constructors = runtimeType.GetConstructors(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                bool builtinScalar=clrType.Kind==StaticTypeKind.Scalar;
                bool defaultable=runtimeType.IsValueType||runtimeType==typeof(string)||runtimeType==typeof(object);
                bool scalarConversion=builtinScalar&&declaration.ConstructorArguments.Count==1&&SignatureAccepts([runtimeType],declaration.ConstructorArguments);
                if (!(declaration.ConstructorArguments.Count == 0 && defaultable) && !scalarConversion && !constructors.Any(constructor => constructor.GetParameters().Length == declaration.ConstructorArguments.Count && SignatureAccepts(constructor.GetParameters().Select(parameter=>parameter.ParameterType).ToArray(),declaration.ConstructorArguments)))
                    Fail(declaration.Line, $"CLR type {declaration.TypeName} has no public constructor with {declaration.ConstructorArguments.Count} argument(s)");
                variables[declaration.VariableName] = declaration.TypeName;
                break;
            case AssignmentStatement assignment:
                AnalyzeExpression(assignment.Value);
                AnalyzeExpression(assignment.Target);
                if(assignment.Target is MemberExpression writeTarget&&typeRegistry.TryGet(Infer(writeTarget.Target),out var writeOwner)&&writeOwner.Properties.TryGetValue(writeTarget.Member,out var writtenProperty)&&!writtenProperty.IsWritable)
                    Fail(assignment.Line,$"CLR property {writeTarget.Member} is read-only");
                var targetType = Infer(assignment.Target);
                if (assignment.Target is VariableExpression variable)
                    targetType = variables.GetValueOrDefault(variable.Name, "pingouin");
                CheckAssignment(targetType, Infer(assignment.Value), assignment.Line, Describe(assignment.Target));
                if (TryGetClrTargetType(assignment.Target, out var propertyType) && InferClrType(assignment.Value) is Type valueType && !CanConvert(valueType, propertyType))
                    Fail(assignment.Line,$"cannot assign CLR value of type {valueType.Name} to {Describe(assignment.Target)} of type {propertyType.Name}");
                break;
            case ExpressionStatement expression:
                AnalyzeExpression(expression.Value);
                break;
            case CallStatement call:
                foreach (var argument in call.Arguments) AnalyzeExpression(argument);
                break;
            case IfStatement conditional:
                AnalyzeExpression(conditional.Condition);
                foreach (var child in conditional.ThenBody) AnalyzeStatement(child);
                foreach (var child in conditional.ElseBody) AnalyzeStatement(child);
                break;
            case WhileStatement loop:
                AnalyzeExpression(loop.Condition);
                foreach (var child in loop.Body) AnalyzeStatement(child);
                break;
            case ForStatement loop:
                AnalyzeStatement(loop.Initializer);
                AnalyzeExpression(loop.Condition);
                AnalyzeStatement(loop.Step);
                foreach (var child in loop.Body) AnalyzeStatement(child);
                break;
            case ForEachStatement loop:
                AnalyzeExpression(loop.Collection);
                variables[loop.Variable] = "pingouin";
                foreach (var child in loop.Body) AnalyzeStatement(child);
                break;
            case ChanceSkipStatement chance:
                AnalyzeStatement(chance.Body);
                break;
            case BlockStatement block:
                foreach (var child in block.Body) AnalyzeStatement(child);
                break;
            case SwitchStatement selection:
                AnalyzeExpression(selection.Value);
                foreach (var @case in selection.Cases)
                    foreach (var child in @case.Body) AnalyzeStatement(child);
                break;
            case FunctionStatement function:
                var savedVariables = new Dictionary<string, string>(variables, StringComparer.Ordinal);
                var savedThisType=currentThisType;
                currentThisType=function.ThisType;
                foreach (var parameter in function.Parameters) variables[parameter] = "pingouin";
                if (function.ThisType is not null)
                    foreach (var field in types.GetValueOrDefault(function.ThisType)?.Fields ?? [])
                        variables[field.Name] = field.TypeName ?? "pingouin";
                foreach (var child in function.Body) AnalyzeStatement(child);
                variables.Clear();
                foreach (var pair in savedVariables) variables.Add(pair.Key, pair.Value);
                currentThisType=savedThisType;
                break;
            case ReturnStatement result:
                AnalyzeExpression(result.Value);
                break;
        }
    }

    private void AnalyzeExpression(Expression? expression)
    {
        switch (expression)
        {
            case null or LiteralExpression or VariableExpression or TypeExpression or LabelValueExpression or ThisExpression:
                break;
            case MemberExpression member:
                AnalyzeExpression(member.Target);
                var ownerType = Infer(member.Target);
                if (typeRegistry.TryGet(ownerType, out var owner) && (owner.Kind is StaticTypeKind.GotoRecord or StaticTypeKind.GotoInterface||owner.ClrType is not null) && !owner.Properties.ContainsKey(member.Member))
                    Fail(member.Line, $"troupeau {ownerType} has no property {member.Member}");
                if(typeRegistry.TryGet(ownerType,out owner)&&owner.Properties.TryGetValue(member.Member,out var property))
                    EnsurePropertyAccess(property.DeclaringTypeName ?? ownerType,property,member.Line);
                break;
            case MethodCallExpression method:
                AnalyzeExpression(method.Target);
                foreach (var argument in method.Arguments) AnalyzeExpression(argument);
                var receiverType = Infer(method.Target);
                if (typeRegistry.TryGet(receiverType, out var receiver) && (receiver.Kind is StaticTypeKind.GotoRecord or StaticTypeKind.GotoInterface||receiver.ClrType is not null))
                {
                    bool declaredMethod = receiver.Methods.TryGetValue(method.Method, out var methodSymbol);
                    bool callableField = receiver.Properties.ContainsKey(method.Method);
                    if (!declaredMethod && !callableField)
                        Fail(method.Line, $"type {receiverType} has no method or callable property {method.Method}");
                    if(callableField)EnsurePropertyAccess(receiver.Properties[method.Method].DeclaringTypeName ?? receiverType,receiver.Properties[method.Method],method.Line);
                    if (declaredMethod)
                    {
                        if (methodSymbol!.ParameterCounts.Count > 0 && !methodSymbol.ParameterCounts.Contains(method.Arguments.Count))
                            Fail(method.Line, $"method {receiverType}@{method.Method} has no overload with {method.Arguments.Count} argument(s); available arities: {string.Join(", ", methodSymbol.ParameterCounts.Order())}");
                        if(methodSymbol!.ClrParameterTypes.Count>0&&!methodSymbol.ClrParameterTypes.Any(signature=>signature.Length==method.Arguments.Count&&SignatureAccepts(signature,method.Arguments)))
                            Fail(method.Line,$"no overload of CLR method {receiverType}@{method.Method} accepts these argument types");
                    }
                }
                break;
            case UnaryExpression unary:
                AnalyzeExpression(unary.Operand);
                break;
            case BinaryExpression binary:
                AnalyzeExpression(binary.Left);
                AnalyzeExpression(binary.Right);
                break;
            case CallExpression call:
                foreach (var argument in call.Arguments) AnalyzeExpression(argument);
                break;
            case UserCallExpression call:
                foreach (var argument in call.Arguments) AnalyzeExpression(argument);
                break;
            case ArrayIndexExpression index:
                AnalyzeExpression(index.Array);
                AnalyzeExpression(index.Index);
                break;
            case ReferenceExpression reference:
                AnalyzeExpression(reference.Target);
                break;
            case LengthExpression length:
                AnalyzeExpression(length.Value);
                break;
            case RandomJumpExpression random:
                foreach (var target in random.Targets)
                {
                    AnalyzeExpression(target.DynamicTarget);
                    AnalyzeExpression(target.Probability);
                }
                break;
            case StackProgramExpression stack:
                ValidateStackProgram(stack);
                break;
            case SecondaryStackTransferExpression transfer:
                AnalyzeExpression(transfer.Value);
                break;
        }
    }

    private int ValidateStackProgram(StackProgramExpression stack)
    {
        var types=new List<string>();
        foreach(var operation in stack.Operations)
        {
            if(operation is null)
            {
                if(types.Count<1)Fail(stack.Line,"suppr has no value to remove from the expression stack");
                types.RemoveAt(types.Count-1);continue;
            }
            if(operation is StackOperatorExpression postfix)
            {
                if(types.Count<2)Fail(postfix.Line,$"postfix operator {postfix.Operator} requires two stack values");
                string right=types[^1],left=types[^2];types.RemoveRange(types.Count-2,2);
                types.Add(InferPostfixResult(postfix.Operator,left,right));continue;
            }
            if(operation is StackProgramExpression nested)
            {
                ValidateStackProgram(nested);types.AddRange(GetStackProgramTypes(nested));continue;
            }
            AnalyzeExpression(operation);
            types.Add(Infer(operation));
        }
        if(types.Count<1)Fail(stack.Line,"expression leaves no value on the stack");
        stackProgramTypes[stack]=types[^1];
        return types.Count;
    }

    private IReadOnlyList<string> GetStackProgramTypes(StackProgramExpression stack)
    {
        var types=new List<string>();
        foreach(var operation in stack.Operations)
        {
            if(operation is null){types.RemoveAt(types.Count-1);continue;}
            if(operation is StackOperatorExpression postfix)
            {
                string right=types[^1],left=types[^2];types.RemoveRange(types.Count-2,2);types.Add(InferPostfixResult(postfix.Operator,left,right));
            }
            else if(operation is StackProgramExpression nested)types.AddRange(GetStackProgramTypes(nested));
            else types.Add(Infer(operation));
        }
        return types;
    }

    private static string InferPostfixResult(string op,string left,string right)
    {
        if(op=="_"||op=="+"&&(left=="chaine"||right=="chaine"))return "chaine";
        if(op is "inf" or "sup" or "diff" or "eg" or "infeg" or "supeg" or "et" or "ou")return "booleen";
        if(IsNumeric(left)&&IsNumeric(right))return left=="chances"||right=="chances"?"chances":"entier";
        return "pingouin";
    }

    private string Infer(Expression? expression) => expression switch
    {
        null => "void",
        LiteralExpression { Value: string } => "chaine",
        LiteralExpression { Value: CharacterValue } => "caractere",
        LiteralExpression { Value: double or int or long } => "entier",
        VariableExpression variable => variables.GetValueOrDefault(variable.Name, "pingouin"),
        ThisExpression => currentThisType ?? "pingouin",
        MemberExpression member when typeRegistry.TryGet(Infer(member.Target), out var owner)
            => owner.Properties.GetValueOrDefault(member.Member)?.TypeName ?? "pingouin",
        ArrayIndexExpression index => Infer(index.Array) is string arrayType && arrayType.EndsWith("[]", StringComparison.Ordinal)
            ? arrayType[..^2]
            : "pingouin",
        StackProgramExpression stack => stackProgramTypes.GetValueOrDefault(stack,"pingouin"),
        _ => "pingouin"
    };

    private void EnsurePropertyAccess(string ownerType,StaticPropertySymbol property,int line)
    {
        if(property.Visibility==PropertyVisibility.Public)return;
        if(currentThisType is null)
            Fail(line,$"property {property.Name} on {ownerType} is {property.Visibility.ToString().ToLowerInvariant()}");
        if(property.Visibility==PropertyVisibility.Private)
        {
            if(currentThisType!=ownerType)Fail(line,$"property {property.Name} on {ownerType} is private");
            return;
        }
        string? current=currentThisType;
        while(current is not null&&typeRegistry.TryGet(current,out var symbol))
        {
            if(current==ownerType)return;
            current=symbol.BaseTypeName;
        }
        Fail(line,$"property {property.Name} on {ownerType} is protected");
    }

    private Type? InferClrType(Expression? expression) => expression switch
    {
        LiteralExpression { Value: string } => typeof(string),
        LiteralExpression { Value: CharacterValue } => typeof(char),
        LiteralExpression { Value: double or int or long } => typeof(double),
        VariableExpression variable when typeRegistry.TryGet(variables.GetValueOrDefault(variable.Name,"pingouin"),out var symbol)&&symbol.ClrType is not null => symbol.ClrType,
        VariableExpression variable => InferScalarClrType(variables.GetValueOrDefault(variable.Name,"pingouin")),
        MemberExpression member when TryGetClrMemberType(member,out var type)=>type,
        MethodCallExpression method when TryGetClrMethodReturnType(method,out var returnType)=>returnType,
        _=>null
    };

    private static Type? InferScalarClrType(string type)=>type switch{"entier"=>typeof(int),"chances"=>typeof(double),"chaine"=>typeof(string),"caractere"=>typeof(char),"booleen"=>typeof(bool),_=>null};

    private bool TryGetClrTargetType(Expression? expression,out Type type)
    {
        if(expression is VariableExpression variable&&typeRegistry.TryGet(variables.GetValueOrDefault(variable.Name,"pingouin"),out var variableType)&&variableType.ClrType is not null){type=variableType.ClrType;return true;}
        if(expression is MemberExpression member&&InferClrType(member.Target) is Type receiverType)
        {
            var property=receiverType.GetProperty(member.Member,System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Instance);
            if(property is not null&&property.GetIndexParameters().Length==0){type=property.PropertyType;return true;}
            var field=receiverType.GetField(member.Member,System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Instance);
            if(field is not null){type=field.FieldType;return true;}
        }
        type=null!;return false;
    }

    private bool TryGetClrMemberType(Expression? expression,out Type type)=>TryGetClrTargetType(expression,out type);

    private bool TryGetClrMethodReturnType(MethodCallExpression expression,out Type type)
    {
        if(InferClrType(expression.Target) is Type receiverType)
        {
            var methods=receiverType.GetMethods(System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Instance)
                .Where(method=>method.Name==expression.Method&&!method.IsSpecialName&&method.GetParameters().Length==expression.Arguments.Count)
                .Where(method=>SignatureAccepts(method.GetParameters().Select(parameter=>parameter.ParameterType).ToArray(),expression.Arguments)).ToArray();
            if(methods.Length>0){type=methods[0].ReturnType;return type!=typeof(void);}
        }
        type=null!;return false;
    }

    private bool SignatureAccepts(IReadOnlyList<Type> parameters,IReadOnlyList<Expression> arguments)
    {
        for(int i=0;i<parameters.Count;i++)
            if(InferClrType(arguments[i]) is Type actual&&!CanConvert(actual,parameters[i]))return false;
        return true;
    }

    private static bool CanConvert(Type source,Type target)
    {
        target=Nullable.GetUnderlyingType(target)??target;
        if(target.IsAssignableFrom(source))return true;
        static bool Numeric(Type type)=>Type.GetTypeCode(type) is TypeCode.Byte or TypeCode.SByte or TypeCode.Int16 or TypeCode.UInt16 or TypeCode.Int32 or TypeCode.UInt32 or TypeCode.Int64 or TypeCode.UInt64 or TypeCode.Single or TypeCode.Double or TypeCode.Decimal;
        return Numeric(source)&&Numeric(target);
    }

    private void CheckAssignment(string target, string value, int line, string destination)
    {
        if (target == "pingouin" || value == "pingouin" || typeRegistry.CanAssign(target, value)) return;
        if (IsNumeric(target) && IsNumeric(value)) return;
        Fail(line, $"cannot assign {value} to {destination} of type {target}");
    }

    private static bool IsNumeric(string type) => type is "entier" or "chances" or "booleen";
    private static string Describe(Expression expression) => expression switch
    {
        VariableExpression variable => variable.Name,
        MemberExpression member => member.Member,
        _ => "expression"
    };
    private static void Fail(int line, string message) => throw new Exception($"GOTO++: line {line}: {message}");
}
