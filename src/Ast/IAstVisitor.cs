namespace Ast;

public interface IAstVisitor
{
    void Visit(Program program);

    void Visit(FunctionDeclaration declaration);

    void Visit(BlockStatement statement);

    void Visit(PrintStatement statement);

    void Visit(ExpressionStatement statement);

    void Visit(VariableDeclarationStatement statement);

    void Visit(AssignmentStatement statement);

    void Visit(ReturnStatement statement);

    void Visit(IntLiteralExpression expression);

    void Visit(VariableExpression expression);

    void Visit(UnaryExpression expression);

    void Visit(BinaryExpression expression);

    void Visit(CallExpression expression);
}