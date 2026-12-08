namespace Ast;

public sealed class AssignmentStatement : Statement
{
    public AssignmentStatement(string name, Expression value)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(value);
        Name = name;
        Value = value;
    }

    public string Name { get; }

    public Expression Value { get; }

    public override void Accept(IAstVisitor visitor) => visitor.Visit(this);
}