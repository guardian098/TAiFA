namespace Ast;

public sealed class Program : AstNode
{
    public Program(IReadOnlyList<Declaration> declarations)
    {
        ArgumentNullException.ThrowIfNull(declarations);
        Declarations = declarations;
    }

    public IReadOnlyList<Declaration> Declarations { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}