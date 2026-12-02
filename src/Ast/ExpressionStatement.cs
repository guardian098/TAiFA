namespace Ast;

public sealed class ExpressionStatement : Statement
{
    public ExpressionStatement(Expression expression)
    {
        ArgumentNullException.ThrowIfNull(expression);
        Expression = expression;
    }

    public Expression Expression { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}