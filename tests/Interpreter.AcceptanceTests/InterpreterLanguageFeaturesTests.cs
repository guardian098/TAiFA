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

        Assert.Equal(expectedOutput, writer.ToString().Replace("\r\n", "\n"));
    }

    public static TheoryData<string, string, string> GetProgramsData()
    {
        return new TheoryData<string, string, string>
        {
            { "void main() { int value = 7; print(value); }", "", "7\n" },
            { "void main() { int value = 2; value = value + 3; print(value); }", "", "5\n" },
            { "int add(int left, int right) { return left + right; } void main() { print(add(2, 3)); }", "", "5\n" },
            { "int answer() { return 42; } void main() { print(answer()); }", "", "42\n" },
            { "void announce() { print(7); } void main() { announce(); }", "", "7\n" },
            { "void show(int value) { print(value); } void main() { show(9); }", "", "9\n" },
            { "int combine(int first, int second) { return first * 10 + second; } void main() { print(combine(readInt(), readInt())); }", "1 2", "12\n" },
            { "void main() { int value = 1; { int value = 2; print(value); } print(value); }", "", "2\n1\n" },
            { "void main() { int width = readInt(); int height = readInt(); print(width * height); }", "4 5", "20\n" },
            { "int maxOfThree(int a, int b, int c) { return max(a, b, c); } void main() { print(maxOfThree(readInt(), readInt(), readInt())); }", "-2 9 4", "9\n" },
            { "void main() { int radius = readInt(); print(314 * radius * radius / 100); }", "10", "314\n" },
        };
    }
}