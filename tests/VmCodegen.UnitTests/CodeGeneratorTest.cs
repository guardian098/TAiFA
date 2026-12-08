using Ast;

using VirtualMachine;

namespace VmCodegen.UnitTests;

public class CodeGeneratorTest
{
    [Theory]
    [MemberData(nameof(GetProgramData))]
    public void GeneratesInstructionsForProgram(Program program, List<Instruction> expected)
    {
        List<Instruction> actual = new CodeGenerator().Generate(program);

        Assert.Equal(expected, actual);
    }

    public static TheoryData<Program, List<Instruction>> GetProgramData()
    {
        return new TheoryData<Program, List<Instruction>>
        {
            {
                CreateProgram(Print(Int(42))),
                [
                    new Instruction(OpCode.Push, 42),
                    new Instruction(OpCode.Print)
                ]
            },
            {
                CreateProgram(Expr(Binary(BinaryOperator.Add, Int(2), Int(3)))),
                [
                    new Instruction(OpCode.Push, 2),
                    new Instruction(OpCode.Push, 3),
                    new Instruction(OpCode.Add),
                    new Instruction(OpCode.Pop)
                ]
            },
            {
                CreateProgram(Expr(Binary(BinaryOperator.Subtract, Int(5), Int(3)))),
                [
                    new Instruction(OpCode.Push, 5),
                    new Instruction(OpCode.Push, 3),
                    new Instruction(OpCode.Sub),
                    new Instruction(OpCode.Pop)
                ]
            },
            {
                CreateProgram(Expr(Binary(BinaryOperator.Multiply, Int(3), Int(4)))),
                [
                    new Instruction(OpCode.Push, 3),
                    new Instruction(OpCode.Push, 4),
                    new Instruction(OpCode.Mul),
                    new Instruction(OpCode.Pop)
                ]
            },
            {
                CreateProgram(Expr(Binary(BinaryOperator.Divide, Int(20), Int(5)))),
                [
                    new Instruction(OpCode.Push, 20),
                    new Instruction(OpCode.Push, 5),
                    new Instruction(OpCode.Div),
                    new Instruction(OpCode.Pop)
                ]
            },
            {
                CreateProgram(Expr(Binary(BinaryOperator.Modulo, Int(17), Int(5)))),
                [
                    new Instruction(OpCode.Push, 17),
                    new Instruction(OpCode.Push, 5),
                    new Instruction(OpCode.Mod),
                    new Instruction(OpCode.Pop)
                ]
            },
            {
                CreateProgram(Expr(Unary(UnaryOperator.Plus, Int(5)))),
                [
                    new Instruction(OpCode.Push, 5),
                    new Instruction(OpCode.Pop)
                ]
            },
            {
                CreateProgram(Expr(Unary(UnaryOperator.Minus, Int(5)))),
                [
                    new Instruction(OpCode.Push, 5),
                    new Instruction(OpCode.Neg),
                    new Instruction(OpCode.Pop)
                ]
            },
            {
                CreateProgram(Expr(Call("sqrt", Int(16)))),
                [
                    new Instruction(OpCode.Push, 16),
                    new Instruction(OpCode.Sqrt),
                    new Instruction(OpCode.Pop)
                ]
            },
            {
                CreateProgram(Expr(Call("abs", Unary(UnaryOperator.Minus, Int(5))))),
                [
                    new Instruction(OpCode.Push, 5),
                    new Instruction(OpCode.Neg),
                    new Instruction(OpCode.Abs),
                    new Instruction(OpCode.Pop)
                ]
            },
            {
                CreateProgram(Expr(Call("min", Int(3), Int(5)))),
                [
                    new Instruction(OpCode.Push, 3),
                    new Instruction(OpCode.Push, 5),
                    new Instruction(OpCode.Min),
                    new Instruction(OpCode.Pop)
                ]
            },
            {
                CreateProgram(Print(Call("min", Int(9), Int(3), Int(7), Int(-2)))),
                [
                    new Instruction(OpCode.Push, 9),
                    new Instruction(OpCode.Push, 3),
                    new Instruction(OpCode.Push, 7),
                    new Instruction(OpCode.Push, -2),
                    new Instruction(OpCode.Min, 4),
                    new Instruction(OpCode.Print)
                ]
            },
            {
                CreateProgram(Expr(Call("max", Int(3), Int(5)))),
                [
                    new Instruction(OpCode.Push, 3),
                    new Instruction(OpCode.Push, 5),
                    new Instruction(OpCode.Max),
                    new Instruction(OpCode.Pop)
                ]
            },
            {
                CreateProgram(Expr(Call("readInt"))),
                [
                    new Instruction(OpCode.Read),
                    new Instruction(OpCode.Pop)
                ]
            },
            {
                CreateProgram(Print(Call(
                    "min",
                    Call("sqrt", Int(16)),
                    Call("abs", Unary(UnaryOperator.Minus, Int(5)))))),
                [
                    new Instruction(OpCode.Push, 16),
                    new Instruction(OpCode.Sqrt),
                    new Instruction(OpCode.Push, 5),
                    new Instruction(OpCode.Neg),
                    new Instruction(OpCode.Abs),
                    new Instruction(OpCode.Min),
                    new Instruction(OpCode.Print)
                ]
            },
            {
                CreateProgram(Print(Int(1)), Print(Int(2))),
                [
                    new Instruction(OpCode.Push, 1),
                    new Instruction(OpCode.Print),
                    new Instruction(OpCode.Push, 2),
                    new Instruction(OpCode.Print)
                ]
            },
            {
                CreateProgram(Expr(Binary(
                    BinaryOperator.Subtract,
                    Int(1),
                    Binary(BinaryOperator.Multiply, Int(2), Int(3))))),
                [
                    new Instruction(OpCode.Push, 1),
                    new Instruction(OpCode.Push, 2),
                    new Instruction(OpCode.Push, 3),
                    new Instruction(OpCode.Mul),
                    new Instruction(OpCode.Sub),
                    new Instruction(OpCode.Pop)
                ]
            },
            {
                CreateProgram(Expr(Unary(UnaryOperator.Minus, Unary(UnaryOperator.Minus, Int(5))))),
                [
                    new Instruction(OpCode.Push, 5),
                    new Instruction(OpCode.Neg),
                    new Instruction(OpCode.Neg),
                    new Instruction(OpCode.Pop)
                ]
            },
        };
    }

    [Fact]
    public void GenerateRejectsNullProgram()
    {
        Assert.Throws<ArgumentNullException>(() => new CodeGenerator().Generate(null!));
    }

    [Fact]
    public void GenerateRejectsUnknownFunctionName()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => new CodeGenerator().Generate(CreateProgram(Expr(Call("unknown")))));

        Assert.Contains("unknown", exception.Message);
    }

    [Theory]
    [MemberData(nameof(GetInvalidBuiltinCallsData))]
    public void GenerateRejectsInvalidBuiltinArity(string name, Expression[] arguments)
    {
        Program program = CreateProgram(Expr(Call(name, arguments)));

        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => new CodeGenerator().Generate(program));

        Assert.Contains("invalid number of arguments", exception.Message);
    }

    public static TheoryData<string, Expression[]> GetInvalidBuiltinCallsData()
    {
        return new TheoryData<string, Expression[]>
        {
            { "sqrt", Array.Empty<Expression>() },
            { "abs", new Expression[] { Int(1), Int(2) } },
            { "min", Array.Empty<Expression>() },
            { "max", Array.Empty<Expression>() },
            { "readInt", new Expression[] { Int(1) } },
        };
    }

    [Fact]
    public void GenerateReturnsNoInstructionsForEmptyMain()
    {
        List<Instruction> instructions = new CodeGenerator().Generate(CreateProgram());

        Assert.Empty(instructions);
    }

    [Fact]
    public void GenerateRejectsUnsupportedBinaryOperator()
    {
        Program program = CreateProgram(Expr(Binary((BinaryOperator)999, Int(1), Int(2))));

        Assert.Throws<ArgumentOutOfRangeException>(() => new CodeGenerator().Generate(program));
    }

    [Fact]
    public void GenerateResetsInstructionsBetweenCalls()
    {
        CodeGenerator generator = new CodeGenerator();
        Program program = CreateProgram(Print(Int(1)), Print(Int(2)));

        List<Instruction> first = generator.Generate(program);
        List<Instruction> second = generator.Generate(program);

        Assert.Equal(first, second);
        Assert.Equal(4, second.Count);
    }

    [Fact]
    public void GeneratesUserFunctionCallAndLoadsParameters()
    {
        FunctionDeclaration add = new FunctionDeclaration(
            FunctionReturnType.Int,
            "add",
            new List<Parameter> { new Parameter("left"), new Parameter("right") },
            new BlockStatement(
                new List<Statement>
                {
                    new ReturnStatement(
                        Binary(
                            BinaryOperator.Add,
                            new VariableExpression("left"),
                            new VariableExpression("right"))),
                }));
        FunctionDeclaration main = new FunctionDeclaration(
            "main",
            new BlockStatement(
                new List<Statement>
                {
                    Print(Call("add", Int(2), Int(3))),
                }));
        Program program = new Program(new List<Declaration> { add, main });

        List<Instruction> instructions = new CodeGenerator().Generate(program);

        Assert.Equal(
            new List<Instruction>
            {
                new Instruction(OpCode.Push, 2),
                new Instruction(OpCode.Push, 3),
                new Instruction(OpCode.Call, 5, 2, 2),
                new Instruction(OpCode.Print),
                new Instruction(OpCode.Halt),
                new Instruction(OpCode.Load, 0),
                new Instruction(OpCode.Load, 1),
                new Instruction(OpCode.Add),
                new Instruction(OpCode.Return),
                new Instruction(OpCode.Push, 0),
                new Instruction(OpCode.Return),
            },
            instructions);
    }

    [Fact]
    public void GeneratesFunctionArgumentsFromLeftToRight()
    {
        FunctionDeclaration combine = new FunctionDeclaration(
            FunctionReturnType.Int,
            "combine",
            new List<Parameter> { new Parameter("first"), new Parameter("second") },
            new BlockStatement(
                new List<Statement>
                {
                    new ReturnStatement(
                        Binary(
                            BinaryOperator.Add,
                            new VariableExpression("first"),
                            new VariableExpression("second"))),
                }));
        Program program = new Program(
            new List<Declaration>
            {
                combine,
                new FunctionDeclaration(
                    "main",
                    new BlockStatement(
                        new List<Statement>
                        {
                            Print(Call("combine", Call("readInt"), Call("readInt"))),
                        })),
            });

        List<Instruction> instructions = new CodeGenerator().Generate(program);

        Assert.Equal(
            new List<Instruction>
            {
                new Instruction(OpCode.Read),
                new Instruction(OpCode.Read),
                new Instruction(OpCode.Call, 5, 2, 2),
                new Instruction(OpCode.Print),
                new Instruction(OpCode.Halt),
                new Instruction(OpCode.Load, 0),
                new Instruction(OpCode.Load, 1),
                new Instruction(OpCode.Add),
                new Instruction(OpCode.Return),
                new Instruction(OpCode.Push, 0),
                new Instruction(OpCode.Return),
            },
            instructions);
    }

    [Fact]
    public void GeneratesSlotsForParametersAndRootVariables()
    {
        FunctionDeclaration add = new FunctionDeclaration(
            FunctionReturnType.Int,
            "add",
            new List<Parameter> { new Parameter("left"), new Parameter("right") },
            new BlockStatement(
                new List<Statement>
                {
                    new VariableDeclarationStatement(
                        "result",
                        Binary(
                            BinaryOperator.Add,
                            new VariableExpression("left"),
                            new VariableExpression("right"))),
                    new ReturnStatement(new VariableExpression("result")),
                }));
        Program program = new Program(
            new List<Declaration>
            {
                new FunctionDeclaration(
                    "main",
                    new BlockStatement(new List<Statement> { Print(Call("add", Int(2), Int(3))) })),
                add,
            });

        List<Instruction> instructions = new CodeGenerator().Generate(program);

        Assert.Equal(
            new List<Instruction>
            {
                new Instruction(OpCode.Push, 2),
                new Instruction(OpCode.Push, 3),
                new Instruction(OpCode.Call, 5, 2, 3),
                new Instruction(OpCode.Print),
                new Instruction(OpCode.Halt),
                new Instruction(OpCode.Load, 0),
                new Instruction(OpCode.Load, 1),
                new Instruction(OpCode.Add),
                new Instruction(OpCode.Store, 2),
                new Instruction(OpCode.Load, 2),
                new Instruction(OpCode.Return),
                new Instruction(OpCode.Push, 0),
                new Instruction(OpCode.Return),
            },
            instructions);
    }

    [Fact]
    public void GeneratesShadowingInitializerBeforeDeclaringInnerVariable()
    {
        Program program = CreateProgram(
            new VariableDeclarationStatement("value", Int(5)),
            new BlockStatement(
                new List<Statement>
                {
                    new VariableDeclarationStatement(
                        "value",
                        Binary(BinaryOperator.Add, new VariableExpression("value"), Int(1))),
                    Print(new VariableExpression("value")),
                }),
            Print(new VariableExpression("value")));

        List<Instruction> instructions = new CodeGenerator().Generate(program);

        Assert.Equal(
            new List<Instruction>
            {
                new Instruction(OpCode.Push, 5),
                new Instruction(OpCode.Store, 0),
                new Instruction(OpCode.Load, 0),
                new Instruction(OpCode.Push, 1),
                new Instruction(OpCode.Add),
                new Instruction(OpCode.Store, 1),
                new Instruction(OpCode.Load, 1),
                new Instruction(OpCode.Print),
                new Instruction(OpCode.Load, 0),
                new Instruction(OpCode.Print),
            },
            instructions);
    }

    [Fact]
    public void GeneratesVariableDeclarationAndAssignment()
    {
        Program program = CreateProgram(
            new VariableDeclarationStatement("value", Int(5)),
            new AssignmentStatement(
                "value",
                Binary(BinaryOperator.Add, new VariableExpression("value"), Int(2))),
            Print(new VariableExpression("value")));

        List<Instruction> instructions = new CodeGenerator().Generate(program);

        Assert.Equal(
            new List<Instruction>
            {
                new Instruction(OpCode.Push, 5),
                new Instruction(OpCode.Store, 0),
                new Instruction(OpCode.Load, 0),
                new Instruction(OpCode.Push, 2),
                new Instruction(OpCode.Add),
                new Instruction(OpCode.Store, 0),
                new Instruction(OpCode.Load, 0),
                new Instruction(OpCode.Print),
            },
            instructions);
    }

    private static Program CreateProgram(params Statement[] statements)
    {
        return new Program(
            new List<Declaration>
            {
                new FunctionDeclaration("main", new BlockStatement(new List<Statement>(statements))),
            });
    }

    private static IntLiteralExpression Int(int value)
    {
        return new IntLiteralExpression(value);
    }

    private static BinaryExpression Binary(BinaryOperator @operator, Expression left, Expression right)
    {
        return new BinaryExpression(@operator, left, right);
    }

    private static UnaryExpression Unary(UnaryOperator @operator, Expression operand)
    {
        return new UnaryExpression(@operator, operand);
    }

    private static CallExpression Call(string name, params Expression[] arguments)
    {
        return new CallExpression(name, arguments);
    }

    private static ExpressionStatement Expr(Expression expression)
    {
        return new ExpressionStatement(expression);
    }

    private static PrintStatement Print(Expression value)
    {
        return new PrintStatement(value);
    }
}