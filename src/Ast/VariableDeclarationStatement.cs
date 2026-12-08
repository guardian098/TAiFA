namespace Ast;

public sealed class VariableDeclarationStatement : Statement
{
    public VariableDeclarationStatement(string name, Expression? initializer)
    {
        ArgumentNullException.ThrowIfNull(name);
        Name = name;
        Initializer = initializer;
    }

    public string Name { get; }

    public Expression? Initializer { get; }

    public override void Accept(IAstVisitor visitor) => visitor.Visit(this);
}