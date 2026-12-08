using System.Globalization;
using System.Text;

using Ast;

namespace Parser.UnitTests;

internal sealed class AstFormatter : IAstVisitor
{
    private readonly StringBuilder _builder = new StringBuilder();

    public string Format(AstNode node)
    {
        _builder.Clear();
        node.Accept(this);

        return _builder.ToString();
    }

    public void Visit(Program program)
    {
        foreach (Declaration declaration in program.Declarations)
        {
            declaration.Accept(this);
        }
    }

    public void Visit(FunctionDeclaration declaration)
    {
        _builder.Append("(func ").Append(declaration.Name).Append(' ');
        declaration.Body.Accept(this);
        _builder.Append(')');
    }

    public void Visit(BlockStatement statement)
    {
        _builder.Append('{');

        foreach (Statement child in statement.Statements)
        {
            child.Accept(this);
        }

        _builder.Append('}');
    }

    public void Visit(PrintStatement statement)
    {
        _builder.Append("(print ");
        statement.Value.Accept(this);
        _builder.Append(')');
    }

    public void Visit(ExpressionStatement statement)
    {
        _builder.Append("(expr ");
        statement.Expression.Accept(this);
        _builder.Append(')');
    }

    public void Visit(IntLiteralExpression expression)
    {
        _builder.Append(expression.Value.ToString(CultureInfo.InvariantCulture));
    }

    public void Visit(UnaryExpression expression)
    {
        _builder.Append(expression.Operator == UnaryOperator.Minus ? "(- " : "(+ ");
        expression.Operand.Accept(this);
        _builder.Append(')');
    }

    public void Visit(BinaryExpression expression)
    {
        _builder.Append('(').Append(GetSymbol(expression.Operator)).Append(' ');
        expression.Left.Accept(this);
        _builder.Append(' ');
        expression.Right.Accept(this);
        _builder.Append(')');
    }

    public void Visit(CallExpression expression)
    {
        _builder.Append('(').Append(expression.Name);

        foreach (Expression argument in expression.Arguments)
        {
            _builder.Append(' ');
            argument.Accept(this);
        }

        _builder.Append(')');
    }

    public void Visit(VariableDeclarationStatement statement)
    {
        _builder.Append("(var ").Append(statement.Name);
        if (statement.Initializer is not null)
        {
            _builder.Append(' ');
            statement.Initializer.Accept(this);
        }

        _builder.Append(')');
    }

    public void Visit(AssignmentStatement statement)
    {
        _builder.Append("(= ").Append(statement.Name).Append(' ');
        statement.Value.Accept(this);
        _builder.Append(')');
    }

    public void Visit(ReturnStatement statement)
    {
        _builder.Append("(return");
        if (statement.Value is not null)
        {
            _builder.Append(' ');
            statement.Value.Accept(this);
        }

        _builder.Append(')');
    }

    public void Visit(VariableExpression expression) => _builder.Append(expression.Name);

    private static string GetSymbol(BinaryOperator @operator)
    {
        return @operator switch
        {
            BinaryOperator.Add => "+",
            BinaryOperator.Subtract => "-",
            BinaryOperator.Multiply => "*",
            BinaryOperator.Divide => "/",
            BinaryOperator.Modulo => "%",
            _ => throw new ArgumentOutOfRangeException(nameof(@operator), @operator, "Unsupported operator."),
        };
    }
}