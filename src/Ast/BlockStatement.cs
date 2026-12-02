namespace Ast;

public sealed class BlockStatement : Statement
{
    public BlockStatement(IReadOnlyList<Statement> statements)
    {
        ArgumentNullException.ThrowIfNull(statements);
        Statements = statements;
    }

    public IReadOnlyList<Statement> Statements { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}