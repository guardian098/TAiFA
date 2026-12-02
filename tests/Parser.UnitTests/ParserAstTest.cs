using Ast;

namespace Parser.UnitTests;

public class ParserAstTest
{
    [Fact]
    public void CanBuildAstForMainFunction()
    {
        Program program = ParserTestHelper.Parse("void main() { print(1 + 2 * 3); }");

        FunctionDeclaration function = Assert.IsType<FunctionDeclaration>(Assert.Single(program.Declarations));
        Assert.Equal("main", function.Name);

        PrintStatement statement = Assert.IsType<PrintStatement>(Assert.Single(function.Body.Statements));

        BinaryExpression addition = Assert.IsType<BinaryExpression>(statement.Value);
        Assert.Equal(BinaryOperator.Add, addition.Operator);
        Assert.Equal(1, Assert.IsType<IntLiteralExpression>(addition.Left).Value);

        BinaryExpression multiplication = Assert.IsType<BinaryExpression>(addition.Right);
        Assert.Equal(BinaryOperator.Multiply, multiplication.Operator);
        Assert.Equal(2, Assert.IsType<IntLiteralExpression>(multiplication.Left).Value);
        Assert.Equal(3, Assert.IsType<IntLiteralExpression>(multiplication.Right).Value);
    }

    [Fact]
    public void CanBuildAstForUnaryAndCallExpressions()
    {
        Program program = ParserTestHelper.Parse("void main() { -sqrt(16); }");

        FunctionDeclaration function = Assert.IsType<FunctionDeclaration>(Assert.Single(program.Declarations));
        ExpressionStatement statement = Assert.IsType<ExpressionStatement>(Assert.Single(function.Body.Statements));

        UnaryExpression negation = Assert.IsType<UnaryExpression>(statement.Expression);
        Assert.Equal(UnaryOperator.Minus, negation.Operator);

        CallExpression call = Assert.IsType<CallExpression>(negation.Operand);
        Assert.Equal("sqrt", call.Name);
        Assert.Equal(16, Assert.IsType<IntLiteralExpression>(Assert.Single(call.Arguments)).Value);
    }
}