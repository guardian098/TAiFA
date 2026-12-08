using VirtualMachine;

namespace Interpreter.AcceptanceTests;

public class InterpreterRuntimeErrorTests
{
    [Theory]
    [MemberData(nameof(GetRuntimeErrorsData))]
    public void ReportsRuntimeErrors(string source, string input, string expectedMessagePart)
    {
        using StringReader reader = new StringReader(input);
        using StringWriter writer = new StringWriter();

        VirtualMachineException exception = Assert.Throws<VirtualMachineException>(
            () => InterpreterFacade.Run(source, reader, writer));

        Assert.Contains(expectedMessagePart, exception.Message);
    }

    [Fact]
    public void KeepsOutputProducedBeforeRuntimeError()
    {
        using StringReader reader = new StringReader(string.Empty);
        using StringWriter writer = new StringWriter();

        Assert.Throws<VirtualMachineException>(
            () => InterpreterFacade.Run("void main() { print(1); print(10 / 0); }", reader, writer));

        Assert.Equal("1\n", writer.ToString().Replace("\r\n", "\n", StringComparison.Ordinal));
    }

    public static TheoryData<string, string, string> GetRuntimeErrorsData()
    {
        return new TheoryData<string, string, string>
        {
            { "void main() { print(1 / 0); }", "", "Division by zero" },
            { "void main() { print(1 % 0); }", "", "Modulo by zero" },
            { "void main() { print(2147483647 + 1); }", "", "Integer overflow" },
            { "void main() { print(sqrt(-1)); }", "", "Square root of a negative number" },
            { "void main() { print(abs(readInt())); }", "-2147483648", "Integer overflow" },
            { "void main() { print(readInt()); }", "", "Unexpected end of input" },
            { "void main() { print(readInt()); }", "not-a-number", "Invalid integer input" },
            { "void main() { print(readInt()); }", "2147483648", "Invalid integer input" },
        };
    }
}