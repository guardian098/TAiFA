namespace Ast;

public sealed class UnaryExpression : Expression
{
    public UnaryExpression(UnaryOperator @operator, Expression operand)
    {
        ArgumentNullException.ThrowIfNull(operand);

        Operator = @operator;
        Operand = operand;
    }

    public UnaryOperator Operator { get; }

    public Expression Operand { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}