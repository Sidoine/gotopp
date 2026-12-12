namespace GotoPP;

// Small, inspectable instruction set. The compiler owns parsing/linking; the VM
// knows only these instructions and the language's value stack.
internal enum OpCode { Constant, Load, LoadType, LoadIndex, LoadMember, LoadThis, ReferenceVariable, ReferenceIndex, ReferenceMember, Dereference, ReferenceKey, NewBaby, NewRecord, NewAnonymousTroupeau, NewClrObject, NewTypedArray, ZapRecord, LoadModule, Duplicate, IsReferenceValid, Exists, LastValue, ParameterCount, Length, ToInteger, ToNumber, ToChance, ToCharacter, Store, StoreLocal, StoreClr, StoreReference, StoreIndex, StoreMember, Add, SuperPlus, Subtract, Multiply, Divide, Modulo, Negate, Compare, BitwiseAnd, BitwiseOr, ShiftLeft, ShiftRight, LogicalNot, LogicalAnd, LogicalOr, ToBoolean, Concat, Call, CallMethod, CallUser, Return, Pop, SecondaryPush, SecondaryPushAll, SecondaryPop, SecondaryPopAll, SecondaryPeek, SecondaryPeekAll, SetErrorHandler, RandomJump, SpawnTask, FinishTask, Jump, JumpIfFalse, SkipByChance, LabelMark, FunctionMetadata, TypeMetadata, Stop, IsType }
internal sealed record Instruction(OpCode Op, object? Operand = null, int Line = 0);
internal sealed record CallSite(string Name, int ArgumentCount);
internal sealed record MethodCallSite(string Name,int ArgumentCount,string? IdentityKey=null);
internal sealed record ClrObjectCreationSite(string TypeName,int ArgumentCount);
internal sealed record ClrVariableStoreSite(string Name,string TypeName,bool IsLocal);
internal sealed record ZapInfo(string TypeName,string VariableName);
internal sealed record TypeTestInfo(string TypeName,bool IsClrType);
internal sealed record ChanceSkipSite(int Percent,string Label);
internal sealed record ResolvedChanceSkip(int Percent,int Target);
internal sealed record RandomJumpSite(IReadOnlyList<(string? Label,bool Dynamic)> Targets,bool Returnable);
internal sealed record ResolvedRandomJumpSite(IReadOnlyList<int?> Targets,bool Returnable);
internal sealed record CharacterValue(char Value);
internal sealed record ChanceValue(double Value);
internal sealed record UserCallSite(string Name, int ArgumentCount);
internal sealed record ResolvedUserCall(int Target, int ArgumentCount);
internal sealed record FunctionInfo(string Name, IReadOnlyList<string> Parameters,string? ThisType=null,bool IsGivre=false);
internal sealed record ResolvedMachineReference(int Target);
