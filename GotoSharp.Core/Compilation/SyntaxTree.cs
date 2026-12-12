namespace GotoPP;

// Parser output contains syntax only. Runtime instructions do not leak into this layer.
internal abstract record Statement(int Line);
internal sealed record LabelStatement(string Name, int SourceLine) : Statement(SourceLine);
internal sealed record StopStatement(int SourceLine) : Statement(SourceLine);
internal sealed record CompilerLevelStatement(int Level,int SourceLine) : Statement(SourceLine);
internal sealed record LoadModuleStatement(string Name,int SourceLine) : Statement(SourceLine);
internal sealed record JumpStatement(string Label, int SourceLine) : Statement(SourceLine);
internal sealed record ConditionalJumpStatement(Expression Condition, string Label, int SourceLine,bool WhenZero=false) : Statement(SourceLine);
internal sealed record AssignmentStatement(Expression Target, string Operator, Expression Value, int SourceLine) : Statement(SourceLine);
internal sealed record CallStatement(string Name, IReadOnlyList<Expression> Arguments, int SourceLine) : Statement(SourceLine);
internal sealed record ExpressionStatement(Expression Value,int SourceLine) : Statement(SourceLine);
internal sealed record StackInstructionStatement(string Operation,int SourceLine) : Statement(SourceLine);
internal sealed record ChanceSkipStatement(int Percent,Statement Body,int SourceLine) : Statement(SourceLine);
internal sealed record StrictVariablesStatement(int SourceLine) : Statement(SourceLine);
internal sealed record ErrorHandlerStatement(string Label,int SourceLine) : Statement(SourceLine);
internal sealed record RandomJumpTarget(string? Label,Expression? DynamicTarget,Expression Probability);
internal sealed record RandomJumpExpression(IReadOnlyList<RandomJumpTarget> Targets,bool Returnable,int SourceLine) : Expression(SourceLine);
internal sealed record FinishTaskStatement(int SourceLine) : Statement(SourceLine);
internal sealed record VariableDeclarationStatement(string Name,string Type,Expression? Initializer,int SourceLine,bool IsZap=false,int ArrayDepth=0) : Statement(SourceLine);
internal sealed record AnonymousTroupeauStatement(string Name,IReadOnlyList<string> Properties,int SourceLine) : Statement(SourceLine);
internal sealed record WhileStatement(Expression Condition, IReadOnlyList<Statement> Body, int SourceLine) : Statement(SourceLine);
internal sealed record ForEachStatement(string Variable,Expression Collection,IReadOnlyList<Statement> Body,int SourceLine) : Statement(SourceLine);
internal sealed record ForStatement(Statement Initializer,Expression Condition,Statement Step,IReadOnlyList<Statement> Body,int SourceLine) : Statement(SourceLine);
internal sealed record IfStatement(Expression Condition, IReadOnlyList<Statement> ThenBody, IReadOnlyList<Statement> ElseBody, int SourceLine) : Statement(SourceLine);
internal sealed record TypeTestStatement(string TypeName,string VariableName,bool IsClrType,IReadOnlyList<Statement> Body,int SourceLine) : Statement(SourceLine);
internal sealed record BreakStatement(int SourceLine) : Statement(SourceLine);
internal sealed record ContinueStatement(int SourceLine) : Statement(SourceLine);
internal sealed record SwitchCase(string? Value, IReadOnlyList<Statement> Body);
internal sealed record SwitchStatement(Expression Value, IReadOnlyList<SwitchCase> Cases, int SourceLine) : Statement(SourceLine);
internal sealed record TypeSwitchCase(string? TypeName,bool IsClrType,IReadOnlyList<Statement> Body);
internal sealed record TypeSwitchStatement(string VariableName,IReadOnlyList<TypeSwitchCase> Cases,int SourceLine) : Statement(SourceLine);
internal sealed record FunctionStatement(string Name, IReadOnlyList<string> Parameters, string? ThisType,bool IsGivre,IReadOnlyList<Statement> Body, int SourceLine,IReadOnlyDictionary<string,string>? ParameterTypes=null,string? CallableName=null) : Statement(SourceLine);
internal sealed record ReturnStatement(Expression? Value, int SourceLine) : Statement(SourceLine);
internal sealed record BlockStatement(IReadOnlyList<Statement> Body,int SourceLine,bool IsLexicalScope=false) : Statement(SourceLine);
internal sealed record EmptyStatement(int SourceLine) : Statement(SourceLine);

internal abstract record Expression(int Line);
internal sealed record LiteralExpression(object Value, int SourceLine,bool IsIntegerLiteral=false) : Expression(SourceLine);
internal sealed record LabelValueExpression(string Name,int SourceLine) : Expression(SourceLine);
internal sealed record BuiltinTypeValue(string Name);
internal sealed record VariableExpression(string Name, int SourceLine) : Expression(SourceLine);
internal sealed record ReferenceExpression(Expression Target,int SourceLine) : Expression(SourceLine);
internal sealed record UnaryExpression(string Operator, Expression Operand, int SourceLine) : Expression(SourceLine);
internal sealed record BinaryExpression(string Operator, Expression Left, Expression Right, int SourceLine) : Expression(SourceLine);
internal sealed record CallExpression(string Name, IReadOnlyList<Expression> Arguments, int SourceLine) : Expression(SourceLine);
internal sealed record ArrayIndexExpression(Expression Array, Expression Index, int SourceLine) : Expression(SourceLine);
internal sealed record UserCallExpression(string Name, IReadOnlyList<Expression> Arguments, int SourceLine) : Expression(SourceLine);
internal sealed record LengthExpression(Expression Value, int SourceLine) : Expression(SourceLine);
internal sealed record ParameterCountExpression(int SourceLine) : Expression(SourceLine);
internal sealed record MemberExpression(Expression Target,string Member,int SourceLine) : Expression(SourceLine);
internal sealed record MethodCallExpression(Expression Target,string Method,IReadOnlyList<Expression> Arguments,int SourceLine) : Expression(SourceLine);
internal sealed record ThisExpression(int SourceLine) : Expression(SourceLine);
internal sealed record DuplicateExpression(int SourceLine) : Expression(SourceLine);
internal sealed record BabyExpression(int SourceLine) : Expression(SourceLine);
internal sealed record StackProgramExpression(IReadOnlyList<Expression?> Operations,int SourceLine) : Expression(SourceLine);
internal sealed record StackOperatorExpression(string Operator,int SourceLine) : Expression(SourceLine);
internal sealed record SecondaryStackTransferExpression(string Operation,Expression Value,int SourceLine) : Expression(SourceLine);
internal sealed record SecondaryStackReadExpression(string Operation,int SourceLine) : Expression(SourceLine);
internal sealed record SpawnTaskExpression(string Label,int SourceLine) : Expression(SourceLine);
internal sealed record TypeExpression(string Name,int SourceLine) : Expression(SourceLine);
internal sealed record BebeExpression(string TypeName,IReadOnlyList<Expression> Arguments,int SourceLine) : Expression(SourceLine);
internal sealed record TypeDeclarationStatement(string Name,IReadOnlyList<RecordFieldInfo> Fields,IReadOnlyList<RecordMethodInfo> Methods,bool IsGivre,bool HasBerger,int SourceLine,string? BaseTypeName=null,string? NamespaceName=null,IReadOnlyList<FunctionStatement>? InlineFunctions=null) : Statement(SourceLine)
{
    public string QualifiedName=>string.IsNullOrEmpty(NamespaceName)?Name:$"{NamespaceName}.{Name}";
}
internal sealed record TypeUnionDeclarationStatement(string Name,string LeftType,string RightType,int SourceLine,string? NamespaceName=null) : Statement(SourceLine)
{
    public string QualifiedName=>string.IsNullOrEmpty(NamespaceName)?Name:$"{NamespaceName}.{Name}";
}
internal sealed record NewInstanceStatement(string TypeName,string VariableName,int ArrayDepth,int SourceLine,bool IsZap=false,IReadOnlyList<Expression>? ConstructorArguments=null) : Statement(SourceLine);
internal sealed record ClrObjectDeclarationStatement(string TypeName,string VariableName,IReadOnlyList<Expression> ConstructorArguments,int SourceLine) : Statement(SourceLine);
internal enum PropertyVisibility { Public, Private, Protected }
internal sealed record RecordFieldInfo(string Name,string? TypeName,int ArrayDepth=0,bool IsGivre=false,bool IsClrType=false,PropertyVisibility Visibility=PropertyVisibility.Public,string? DeclaringTypeName=null);
internal sealed record RecordMethodInfo(string Name,bool IsGivre=false,string? LabelName=null,string? DeclaringTypeName=null,string? IdentityKey=null,IReadOnlyList<string?>? ParameterTypes=null);
internal sealed record TypedArrayInfo(string TypeName,int ArrayDepth);
internal sealed record RecordTypeInfo(string Name,IReadOnlyList<RecordFieldInfo> Fields,IReadOnlyList<RecordMethodInfo> Methods,bool IsGivre,string? ConstructorName);
internal sealed record ParsedProgram(IReadOnlyList<Statement> Statements);
