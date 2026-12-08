using Parser;

namespace Interpreter.AcceptanceTests;

public class InterpreterLanguageFeaturesTests
{
    [Theory]
    [MemberData(nameof(GetProgramsData))]
    public void ExecutesVariablesAndUserDefinedFunctions(
        string source,
        string input,
        string expectedOutput)
    {
        using StringReader reader = new StringReader(input);
        using StringWriter writer = new StringWriter();

        InterpreterFacade.Run(source, reader, writer);

        Assert.Equal(expectedOutput, NormalizeNewLines(writer.ToString()));
    }

    [Theory]
    [MemberData(nameof(GetInvalidProgramsData))]
    public void RejectsSemanticallyInvalidPrograms(string source, string expectedMessagePart)
    {
        using StringReader reader = new StringReader(string.Empty);
        using StringWriter writer = new StringWriter();

        ParserException exception = Assert.Throws<ParserException>(
            () => InterpreterFacade.Run(source, reader, writer));

        Assert.Contains(expectedMessagePart, exception.Message);
        Assert.Empty(writer.ToString());
    }

    public static TheoryData<string, string, string> GetProgramsData()
    {
        return new TheoryData<string, string, string>
        {
            { "void main() { int value; print(value); }", "", "0\n" },
            { "void main() { int value = 7; print(value); }", "", "7\n" },
            { "void main() { int value = 2; value = value + 3; print(value); }", "", "5\n" },
            { "int add(int left, int right) { int result = left + right; return result; } void main() { print(add(2, 3)); }", "", "5\n" },
            { "int answer() { return 42; } void main() { print(answer()); }", "", "42\n" },
            { "int early() { return 7; print(9); } void main() { print(early()); }", "", "7\n" },
            { "void announce() { print(7); return; } void main() { announce(); }", "", "7\n" },
            { "void show(int value) { print(value); } void main() { show(9); }", "", "9\n" },
            { "int defaultValue() { } void main() { print(defaultValue()); }", "", "0\n" },
            { "void main() { int value = 1; { int value = 2; print(value); } print(value); }", "", "2\n1\n" },
            { "void main() { int value = 5; { int value = value + 1; print(value); } print(value); }", "", "6\n5\n" },
            { "int update(int value) { { int value = value + 1; print(value); } return value; } void main() { print(update(4)); }", "", "5\n4\n" },
            { "void main() { { } print(1); }", "", "1\n" },
            { "int later(int value) { return value + 1; } int earlier(int value) { return later(value); } void main() { print(earlier(4)); }", "", "5\n" },
            { "int amount() { return 7; } void main() { int amount = 3; print(amount); print(amount()); }", "", "3\n7\n" },
            { "void main() { int sqrt = 9; print(sqrt); print(sqrt(16)); }", "", "9\n4\n" },
            { "void main() { print(abs(-5)); print(sqrt(17)); print(min(3, 5)); print(max(3, 5)); print(min(42)); print(max(42)); }", "", "5\n4\n3\n5\n42\n42\n" },
            { "void main() { int width = readInt(); int height = readInt(); print(width * height); }", "4 5", "20\n" },
            { "int combine(int first, int second) { return first * 10 + second; } void main() { print(combine(readInt(), readInt())); }", "1 2", "12\n" },
            { "int maxOfThree(int a, int b, int c) { return max(a, b, c); } void main() { print(maxOfThree(readInt(), readInt(), readInt())); }", "-2 9 4", "9\n" },
            { "int circleArea(int radius) { return 314 * radius * radius / 100; } void main() { print(circleArea(readInt())); }", "10", "314\n" },
            { "void main() { int radius = readInt(); print(314 * radius * radius / 100); }", "10", "314\n" },
        };
    }

    public static TheoryData<string, string> GetInvalidProgramsData()
    {
        return new TheoryData<string, string>
        {
            { "int calculate() { return; } void main() { }", "must return a value" },
            { "void announce() { return 1; } void main() { }", "cannot return a value" },
            { "void announce() { } void main() { print(announce()); }", "standalone expression statement" },
            { "void announce() { } void main() { announce() + 1; }", "standalone expression statement" },
            { "void announce() { } int consume(int value) { return value; } void main() { consume(announce()); }", "standalone expression statement" },
            { "void announce() { } void main() { int value = announce(); }", "standalone expression statement" },
            { "void announce() { } void main() { int value = 0; value = announce(); }", "standalone expression statement" },
            { "void announce() { } int calculate() { return announce(); } void main() { }", "standalone expression statement" },
            { "void main() { print(unknown(1)); }", "Unknown function 'unknown'" },
            { "void helper() { main(); } void main() { }", "entry-point function 'main' cannot be called" },
            { "int add(int left, int right) { return left + right; } void main() { print(add(1)); }", "expects 2 argument" },
            { "void main() { print(min()); }", "invalid number of arguments" },
            { "void main() { print(max()); }", "invalid number of arguments" },
            { "void main() { print(sqrt()); }", "invalid number of arguments" },
            { "void main() { print(abs(1, 2)); }", "invalid number of arguments" },
            { "void main() { print(readInt(1)); }", "invalid number of arguments" },
            { "void main() { print(value); int value = 1; }", "Undefined variable 'value'" },
            { "void main() { int value = value + 1; }", "Undefined variable 'value'" },
            { "void main() { { int value = 1; } print(value); }", "Undefined variable 'value'" },
            { "void main() { value = 1; }", "Undefined variable 'value'" },
            { "void main() { int value = 1; int value = 2; }", "already declared in this scope" },
            { "int identity(int value) { int value = 2; return value; } void main() { }", "already declared in this scope" },
            { "void main() { int print = 1; }", "reserved for the output statement" },
            { "int sqrt(int value) { return value; } void main() { }", "Function name 'sqrt' is reserved" },
            { "void print() { } void main() { }", "Function name 'print' is reserved" },
            { "void main(int value) { }", "must have signature 'void main()'" },
            { "int main() { return 0; }", "must have signature 'void main()'" },
            { "void main() { } void main() { }", "declared more than once" },
            { "void helper() { } void helper() { } void main() { }", "declared more than once" },
        };
    }

    private static string NormalizeNewLines(string value)
    {
        return value.Replace("\r\n", "\n", StringComparison.Ordinal);
    }
}