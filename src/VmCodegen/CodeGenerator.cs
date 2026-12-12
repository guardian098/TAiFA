using Ast;

using VirtualMachine;

namespace VmCodegen;

public sealed class CodeGenerator : IAstVisitor
{
    private List<Instruction> _instructions = new List<Instruction>();
    private readonly Dictionary<string, FunctionDeclaration> _functions = new Dictionary<string, FunctionDeclaration>(StringComparer.Ordinal);
    private readonly Dictionary<string, int> _functionAddresses = new Dictionary<string, int>(StringComparer.Ordinal);
    private readonly Dictionary<string, int> _functionLocalCounts = new Dictionary<string, int>(StringComparer.Ordinal);
    private readonly List<(int InstructionIndex, string Name)> _callFixups = new List<(int, string)>();
    private readonly Dictionary<string, Stack<int>> _variables = new Dictionary<string, Stack<int>>(StringComparer.Ordinal);
    private readonly Stack<List<string>> _scopes = new Stack<List<string>>();
    private int _nextSlot;

    public List<Instruction> Generate(Program program)
    {
        ArgumentNullException.ThrowIfNull(program);
        program.Accept(this);
        return _instructions;
    }

    public void Visit(Program program)
    {
        ArgumentNullException.ThrowIfNull(program);

        _instructions = new List<Instruction>();
        _functions.Clear();
        _functionAddresses.Clear();
        _functionLocalCounts.Clear();
        _callFixups.Clear();

        foreach (Declaration item in program.Declarations)
        {
            if (item is not FunctionDeclaration function)
            {
                throw new ArgumentException("Only function declarations are supported at program scope.", nameof(program));
            }

            if (!_functions.TryAdd(function.Name, function))
            {
                throw new ArgumentException($"Duplicate function '{function.Name}'.", nameof(program));
            }
        }

        if (!_functions.TryGetValue(Builtins.EntryPointName, out FunctionDeclaration? main) || main is null)
        {
            throw new ArgumentException($"Missing {Builtins.EntryPointName} function.", nameof(program));
        }

        CompileFunction(main, true);

        if (_functions.Count > 1)
        {
            _instructions.Add(new Instruction(OpCode.Halt));
        }

        foreach (Declaration item in program.Declarations)
        {
            FunctionDeclaration function = (FunctionDeclaration)item;

            if (function.Name != Builtins.EntryPointName)
            {
                CompileFunction(function, false);
            }
        }

        foreach ((int instructionIndex, string name) in _callFixups)
        {
            if (!_functionAddresses.TryGetValue(name, out int address))
            {
                throw new ArgumentException($"Unknown function '{name}'.", nameof(program));
            }

            Instruction old = _instructions[instructionIndex];
            _instructions[instructionIndex] = old with
            {
                Operand = address,
                Operand3 = _functionLocalCounts[name],
            };
        }
    }

    public void Visit(FunctionDeclaration declaration)
    {
        CompileFunction(declaration, declaration.Name == Builtins.EntryPointName);
    }

    public void Visit(BlockStatement statement)
    {
        EnterScope();

        foreach (Statement child in statement.Statements)
        {
            child.Accept(this);
        }

        ExitScope();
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

    public void Visit(VariableDeclarationStatement statement)
    {
        if (statement.Initializer is not null)
        {
            // Инициализатор вычисляется до объявления нового имени в текущей области.
            statement.Initializer.Accept(this);
        }
        else
        {
            _instructions.Add(new Instruction(OpCode.Push, 0));
        }

        int slot = DeclareSlot(statement.Name);
        _instructions.Add(new Instruction(OpCode.Store, slot));
    }

    public void Visit(AssignmentStatement statement)
    {
        statement.Value.Accept(this);
        _instructions.Add(new Instruction(OpCode.Store, ResolveSlot(statement.Name)));
    }

    public void Visit(ReturnStatement statement)
    {
        if (statement.Value is null)
        {
            _instructions.Add(new Instruction(OpCode.Push, 0));
        }
        else
        {
            statement.Value.Accept(this);
        }

        _instructions.Add(new Instruction(OpCode.Return));
    }

    public void Visit(IntLiteralExpression expression)
    {
        _instructions.Add(new Instruction(OpCode.Push, expression.Value));
    }

    public void Visit(VariableExpression expression)
    {
        _instructions.Add(new Instruction(OpCode.Load, ResolveSlot(expression.Name)));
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

        OpCode code = expression.Operator switch
        {
            BinaryOperator.Add => OpCode.Add,
            BinaryOperator.Subtract => OpCode.Sub,
            BinaryOperator.Multiply => OpCode.Mul,
            BinaryOperator.Divide => OpCode.Div,
            BinaryOperator.Modulo => OpCode.Mod,
            _ => throw new ArgumentOutOfRangeException(nameof(expression)),
        };

        _instructions.Add(new Instruction(code));
    }

    public void Visit(CallExpression expression)
    {
        if (_functions.TryGetValue(expression.Name, out FunctionDeclaration? function) && function is not null)
        {
            if (function.Parameters.Count != expression.Arguments.Count)
            {
                throw new ArgumentException(
                    $"Function '{expression.Name}' expects {function.Parameters.Count} argument(s).");
            }

            foreach (Expression argument in expression.Arguments)
            {
                argument.Accept(this);
            }

            int index = _instructions.Count;
            _instructions.Add(new Instruction(OpCode.Call, 0, expression.Arguments.Count, 0));
            _callFixups.Add((index, expression.Name));
            return;
        }

        if (Builtins.Arities.TryGetValue(expression.Name, out int builtinArity))
        {
            bool hasInvalidArity = builtinArity >= 0
                ? expression.Arguments.Count != builtinArity
                : expression.Arguments.Count == 0;

            if (hasInvalidArity)
            {
                throw new ArgumentException($"Function '{expression.Name}' has invalid number of arguments.");
            }

            foreach (Expression argument in expression.Arguments)
            {
                argument.Accept(this);
            }

            OpCode builtin = expression.Name switch
            {
                Builtins.Sqrt => OpCode.Sqrt,
                Builtins.Abs => OpCode.Abs,
                Builtins.Min => OpCode.Min,
                Builtins.Max => OpCode.Max,
                Builtins.ReadInt => OpCode.Read,
                _ => throw new InvalidOperationException($"Unknown builtin '{expression.Name}'."),
            };

            int operand = 0;
            if ((expression.Name == Builtins.Min || expression.Name == Builtins.Max)
                && expression.Arguments.Count != 2)
            {
                operand = expression.Arguments.Count;
            }

            _instructions.Add(new Instruction(builtin, operand));
            return;
        }

        throw new ArgumentException($"Unknown function '{expression.Name}'.");
    }

    private void CompileFunction(FunctionDeclaration function, bool isMain)
    {
        _functionAddresses[function.Name] = _instructions.Count;
        _variables.Clear();
        _scopes.Clear();
        _nextSlot = 0;

        EnterScope();

        foreach (Parameter parameter in function.Parameters)
        {
            DeclareSlot(parameter.Name);
        }

        // Параметры и инструкции корневого блока функции находятся в одной области.
        foreach (Statement statement in function.Body.Statements)
        {
            statement.Accept(this);
        }

        _functionLocalCounts[function.Name] = _nextSlot;

        if (!isMain)
        {
            _instructions.Add(new Instruction(OpCode.Push, 0));
            _instructions.Add(new Instruction(OpCode.Return));
        }

        ExitScope();
    }

    private void EnterScope()
    {
        _scopes.Push(new List<string>());
    }

    private void ExitScope()
    {
        foreach (string name in _scopes.Pop())
        {
            Stack<int> slots = _variables[name];
            slots.Pop();

            if (slots.Count == 0)
            {
                _variables.Remove(name);
            }
        }
    }

    private int DeclareSlot(string name)
    {
        if (_scopes.Peek().Contains(name, StringComparer.Ordinal))
        {
            throw new ArgumentException($"Variable '{name}' is already declared in this scope.");
        }

        if (!_variables.TryGetValue(name, out Stack<int>? slots))
        {
            slots = new Stack<int>();
            _variables.Add(name, slots);
        }

        int slot = _nextSlot++;
        slots.Push(slot);
        _scopes.Peek().Add(name);
        return slot;
    }

    private int ResolveSlot(string name)
    {
        if (!_variables.TryGetValue(name, out Stack<int>? slots) || slots.Count == 0)
        {
            throw new ArgumentException($"Undefined variable '{name}'.");
        }

        return slots.Peek();
    }
}