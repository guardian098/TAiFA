namespace Ast;

public sealed class VariableExpression : Expression
{
    public VariableExpression(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        Name = name;
    }

    public string Name { get; }

    public override void Accept(IAstVisitor visitor) => visitor.Visit(this);
}