namespace Ast;

public sealed class IntLiteralExpression : Expression
{
    public IntLiteralExpression(int value)
    {
        Value = value;
    }

    public int Value { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}