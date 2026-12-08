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

    [Fact]
    public void CanBuildAstForVariablesAndTypedFunction()
    {
        Program program = ParserTestHelper.Parse(
            "int add(int left, int right) { int result = left + right; return result; } " +
            "void main() { int value = add(2, 3); value = value + 1; print(value); }");

        FunctionDeclaration add = Assert.IsType<FunctionDeclaration>(program.Declarations[0]);
        Assert.Equal(FunctionReturnType.Int, add.ReturnType);
        Assert.Equal("add", add.Name);
        Assert.Equal(new[] { "left", "right" }, add.Parameters.Select(parameter => parameter.Name));

        VariableDeclarationStatement resultDeclaration =
            Assert.IsType<VariableDeclarationStatement>(Assert.Single(add.Body.Statements.OfType<VariableDeclarationStatement>()));
        Assert.Equal("result", resultDeclaration.Name);

        ReturnStatement returnStatement = Assert.IsType<ReturnStatement>(add.Body.Statements[1]);
        Assert.Equal("result", Assert.IsType<VariableExpression>(returnStatement.Value!).Name);

        FunctionDeclaration main = Assert.IsType<FunctionDeclaration>(program.Declarations[1]);
        Assert.Equal(FunctionReturnType.Void, main.ReturnType);
        Assert.IsType<VariableDeclarationStatement>(main.Body.Statements[0]);
        Assert.IsType<AssignmentStatement>(main.Body.Statements[1]);
        Assert.IsType<PrintStatement>(main.Body.Statements[2]);
    }

    [Fact]
    public void AllowsEmptyNestedBlocks()
    {
        Program program = ParserTestHelper.Parse("void main() { { } }");

        BlockStatement nestedBlock = Assert.IsType<BlockStatement>(
            Assert.Single(Assert.IsType<FunctionDeclaration>(Assert.Single(program.Declarations)).Body.Statements));

        Assert.Empty(nestedBlock.Statements);
    }
}