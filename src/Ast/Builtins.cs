namespace Ast;

public static class Builtins
{
    public const string EntryPointName = "main";

    public const string Print = "print";

    public const string Sqrt = "sqrt";
    public const string Abs = "abs";
    public const string Min = "min";
    public const string Max = "max";
    public const string ReadInt = "readInt";

    public static readonly IReadOnlyDictionary<string, int> Arities = new Dictionary<string, int>(StringComparer.Ordinal)
    {
        { Sqrt, 1 },
        { Abs, 1 },
        { Min, -1 },
        { Max, -1 },
        { ReadInt, 0 },
    };

    public static bool IsValidArity(int arity, int argumentCount)
    {
        return arity >= 0
            ? argumentCount == arity
            : argumentCount != 0;
    }
}