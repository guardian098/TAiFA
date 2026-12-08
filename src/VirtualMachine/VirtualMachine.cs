using System.Globalization;
using System.Text;

namespace VirtualMachine;

public class VirtualMachine
{
    private readonly IReadOnlyList<Instruction> _instructions;
    private readonly Stack<int> _stack = new Stack<int>();
    private readonly Stack<CallFrame> _frames = new Stack<CallFrame>();
    private readonly TextWriter _output;
    private readonly TextReader _input;
    private int[] _locals = Array.Empty<int>();
    private int _ip;

    public VirtualMachine(IReadOnlyList<Instruction> instructions, TextWriter? output = null, TextReader? input = null)
    {
        ArgumentNullException.ThrowIfNull(instructions);
        _instructions = instructions;
        _output = output ?? Console.Out;
        _input = input ?? Console.In;
    }

    public void Run()
    {
        while (_ip < _instructions.Count)
        {
            Instruction instruction = _instructions[_ip++];
            try
            {
                switch (instruction.Code)
                {
                    case OpCode.Push:
                        _stack.Push(instruction.Operand);
                        break;
                    case OpCode.Pop:
                        Pop();
                        break;
                    case OpCode.Add:
                        Binary((left, right) => checked(left + right));
                        break;
                    case OpCode.Sub:
                        Binary((left, right) => checked(left - right));
                        break;
                    case OpCode.Mul:
                        Binary((left, right) => checked(left * right));
                        break;
                    case OpCode.Div:
                        Binary((left, right) => right == 0
                            ? throw new VirtualMachineException("Division by zero.")
                            : checked(left / right));
                        break;
                    case OpCode.Mod:
                        Binary((left, right) => right == 0
                            ? throw new VirtualMachineException("Modulo by zero.")
                            : left == int.MinValue && right == -1
                                ? throw new OverflowException()
                                : left % right);
                        break;
                    case OpCode.Neg:
                        _stack.Push(checked(-Pop()));
                        break;
                    case OpCode.Abs:
                    {
                        int value = Pop();
                        if (value == int.MinValue)
                        {
                            throw new OverflowException();
                        }

                        _stack.Push(Math.Abs(value));
                        break;
                    }

                    case OpCode.Sqrt:
                    {
                        int value = Pop();
                        if (value < 0)
                        {
                            throw new VirtualMachineException("Square root of a negative number.");
                        }

                        _stack.Push((int)Math.Sqrt(value));
                        break;
                    }

                    case OpCode.Min:
                        _stack.Push(ReduceArguments(instruction.Operand, Math.Min));
                        break;
                    case OpCode.Max:
                        _stack.Push(ReduceArguments(instruction.Operand, Math.Max));
                        break;
                    case OpCode.Print:
                        _output.WriteLine(Pop().ToString(CultureInfo.InvariantCulture));
                        break;
                    case OpCode.Read:
                        _stack.Push(ReadInt());
                        break;
                    case OpCode.Load:
                        _stack.Push(GetLocal(instruction.Operand));
                        break;
                    case OpCode.Store:
                        SetLocal(instruction.Operand, Pop());
                        break;
                    case OpCode.Jump:
                        if (_locals.Length == 0)
                        {
                            _locals = new int[instruction.Operand2];
                        }

                        _ip = instruction.Operand;
                        break;
                    case OpCode.Call:
                        Call(instruction);
                        break;
                    case OpCode.Return:
                        Return();
                        break;
                    case OpCode.Halt:
                        return;
                    default:
                        throw new VirtualMachineException($"Unsupported instruction code: {instruction.Code}");
                }
            }
            catch (OverflowException exception)
            {
                throw new VirtualMachineException("Integer overflow during execution.", exception);
            }
        }
    }

    private void Binary(Func<int, int, int> operation)
    {
        int right = Pop();
        int left = Pop();
        _stack.Push(operation(left, right));
    }

    private void Call(Instruction instruction)
    {
        int[] arguments = new int[instruction.Operand2];
        for (int index = arguments.Length - 1; index >= 0; index--)
        {
            arguments[index] = Pop();
        }

        _frames.Push(new CallFrame(_ip, _stack.Count, _locals));
        _locals = new int[instruction.Operand3];
        Array.Copy(arguments, _locals, arguments.Length);
        _ip = instruction.Operand;
    }

    private void Return()
    {
        int result = Pop();
        if (_frames.Count == 0)
        {
            _ip = _instructions.Count;
            return;
        }

        CallFrame frame = _frames.Pop();
        while (_stack.Count > frame.StackDepth)
        {
            Pop();
        }

        _locals = frame.Locals;
        _ip = frame.ReturnAddress;
        _stack.Push(result);
    }

    private int GetLocal(int index)
    {
        if (index < 0)
        {
            throw new VirtualMachineException("Invalid local variable slot.");
        }

        if (index >= _locals.Length)
        {
            Array.Resize(ref _locals, index + 1);
        }

        return _locals[index];
    }

    private void SetLocal(int index, int value)
    {
        if (index < 0)
        {
            throw new VirtualMachineException("Invalid local variable slot.");
        }

        if (index >= _locals.Length)
        {
            Array.Resize(ref _locals, index + 1);
        }

        _locals[index] = value;
    }

    private int ReduceArguments(int count, Func<int, int, int> operation)
    {
        if (count == 0)
        {
            count = 2;
        }

        if (count < 1)
        {
            throw new VirtualMachineException("A variadic function requires at least one argument.");
        }

        int[] values = new int[count];
        for (int index = count - 1; index >= 0; index--)
        {
            values[index] = Pop();
        }

        int result = values[0];
        for (int index = 1; index < values.Length; index++)
        {
            result = operation(result, values[index]);
        }

        return result;
    }

    private int Pop()
    {
        if (_stack.Count == 0)
        {
            throw new VirtualMachineException("Stack underflow.");
        }

        return _stack.Pop();
    }

    private static bool IsInputWhitespace(char value) => value is ' ' or '\t' or '\n' or '\r' or '\f';

    private int ReadInt()
    {
        int symbol;
        do
        {
            symbol = _input.Read();
        }
        while (symbol != -1 && IsInputWhitespace((char)symbol));

        if (symbol == -1)
        {
            throw new VirtualMachineException("Unexpected end of input.");
        }

        StringBuilder token = new StringBuilder();
        while (symbol != -1 && !IsInputWhitespace((char)symbol))
        {
            token.Append((char)symbol);
            symbol = _input.Read();
        }

        string text = token.ToString();
        if (!int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int value))
        {
            throw new VirtualMachineException($"Invalid integer input '{text}'.");
        }

        return value;
    }

    private sealed record CallFrame(int ReturnAddress, int StackDepth, int[] Locals);
}