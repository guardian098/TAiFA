namespace Ast;

public sealed class PrintStatement : Statement
{
    public PrintStatement(Expression value)
    {
        ArgumentNullException.ThrowIfNull(value);
        Value = value;
    }

    public Expression Value { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}