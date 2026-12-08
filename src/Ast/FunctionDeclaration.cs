namespace Ast;

public sealed class FunctionDeclaration : Declaration
{
    public FunctionDeclaration(
        FunctionReturnType returnType,
        string name,
        IReadOnlyList<Parameter> parameters,
        BlockStatement body)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(parameters);
        ArgumentNullException.ThrowIfNull(body);

        ReturnType = returnType;
        Name = name;
        Parameters = parameters.ToArray();
        Body = body;
    }

    public FunctionDeclaration(string name, BlockStatement body)
        : this(FunctionReturnType.Void, name, Array.Empty<Parameter>(), body)
    {
    }

    public FunctionReturnType ReturnType { get; }

    public string Name { get; }

    public IReadOnlyList<Parameter> Parameters { get; }

    public BlockStatement Body { get; }

    public override void Accept(IAstVisitor visitor) => visitor.Visit(this);
}