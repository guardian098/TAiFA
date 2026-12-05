using Ast;

using VirtualMachine;

namespace VmCodegen;

public sealed class CodeGenerator : IAstVisitor
{
    private List<Instruction> _instructions = new List<Instruction>();

    public List<Instruction> Generate(Program program)
    {
        ArgumentNullException.ThrowIfNull(program);

        _instructions = new List<Instruction>();
        program.Accept(this);

        return _instructions;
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
        declaration.Body.Accept(this);
    }

    public void Visit(BlockStatement statement)
    {
        foreach (Statement child in statement.Statements)
        {
            child.Accept(this);
        }
    }

    public void Visit(PrintStatement statement)
    {
        statement.Value.Accept(this);
        _instructions.Add(new Instruction(OpCode.Print));
    }

    public void Visit(ExpressionStatement statement)
    {
        statement.Expression.Accept(this);
        _instructions.Add(new Instruction(OpCode.Pop));
    }

    public void Visit(IntLiteralExpression expression)
    {
        _instructions.Add(new Instruction(OpCode.Push, expression.Value));
    }

    public void Visit(UnaryExpression expression)
    {
        expression.Operand.Accept(this);

        if (expression.Operator == UnaryOperator.Minus)
        {
            _instructions.Add(new Instruction(OpCode.Neg));
        }
    }

    public void Visit(BinaryExpression expression)
    {
        expression.Left.Accept(this);
        expression.Right.Accept(this);
        _instructions.Add(new Instruction(GetOpCode(expression.Operator)));
    }

    public void Visit(CallExpression expression)
    {
        foreach (Expression argument in expression.Arguments)
        {
            argument.Accept(this);
        }

        OpCode code = GetOpCode(expression.Name);
        int operand = (expression.Name is "min" or "max") && expression.Arguments.Count != 2
            ? expression.Arguments.Count
            : 0;
        _instructions.Add(new Instruction(code, operand));
    }

    private static OpCode GetOpCode(BinaryOperator @operator)
    {
        return @operator switch
        {
            BinaryOperator.Add => OpCode.Add,
            BinaryOperator.Subtract => OpCode.Sub,
            BinaryOperator.Multiply => OpCode.Mul,
            BinaryOperator.Divide => OpCode.Div,
            BinaryOperator.Modulo => OpCode.Mod,
            _ => throw new ArgumentOutOfRangeException(nameof(@operator), @operator, "Unsupported binary operator."),
        };
    }

    private static OpCode GetOpCode(string functionName)
    {
        return functionName switch
        {
            "sqrt" => OpCode.Sqrt,
            "abs" => OpCode.Abs,
            "min" => OpCode.Min,
            "max" => OpCode.Max,
            "readInt" => OpCode.Read,
            _ => throw new ArgumentException($"Unsupported function '{functionName}'.", nameof(functionName)),
        };
    }
}