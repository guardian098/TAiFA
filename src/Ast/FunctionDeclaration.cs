namespace Ast;

public sealed class FunctionDeclaration : Declaration
{
    public FunctionDeclaration(string name, BlockStatement body)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(body);

        Name = name;
        Body = body;
    }

    public string Name { get; }

    public BlockStatement Body { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}