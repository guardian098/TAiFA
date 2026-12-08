namespace Ast;

public sealed record Parameter
{
    public Parameter(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        Name = name;
    }

    public string Name { get; }
}