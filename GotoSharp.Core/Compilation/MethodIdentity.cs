namespace GotoPP;

internal static class MethodIdentity
{
    public static string Create(string name,string declaringType,IReadOnlyList<string?> parameterTypes)
        =>$"{declaringType}::{name}({string.Join(",",parameterTypes.Select(type=>type??"pingouin"))})";

    public static string Create(FunctionStatement function)
    {
        string name=function.CallableName??function.Name;
        return Create(name,function.ThisType??"",function.Parameters.Select(parameter=>function.ParameterTypes?.GetValueOrDefault(parameter)).ToArray());
    }
}
