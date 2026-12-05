namespace Interpreter.AcceptanceTests;

public class InterpreterTest
{
    [Theory]
    [MemberData(nameof(GetProgramData))]
    public void ExecuteProgram(string source, string expected)
    {
        Assert.Equal(expected, Run(source));
    }

    [Theory]
    [MemberData(nameof(GetProgramWithInputData))]
    public void ExecuteProgramWithInput(string source, string input, string expected)
    {
        Assert.Equal(expected, Run(source, input));
    }

    public static TheoryData<string, string> GetProgramData()
    {
        return new TheoryData<string, string>
        {
            { "void main() { }", "" },
            { "void main() { /* комментарий */ print(42); }", "42\n" },
            { "void main()\n{\n\tprint(1);\n}", "1\n" },
            { "void main() { print(1); print(2); }", "1\n2\n" },
            {
                "void main() { print(7 / 2); print(7 % 2); print(abs(-5)); print(sqrt(16)); print(min(3, 5)); print(max(3, 5)); }",
                "3\n1\n5\n4\n3\n5\n"
            },
            { "void main() { print(min(sqrt(16), abs(-5))); }", "4\n" },
            { "void main() { print(min(9, 3, 7, -2, 5)); print(max(-8, -3, -11, -4)); }", "-2\n-3\n" },
            { "void main() { print(min(42)); print(max(42)); }", "42\n42\n" },
            { "void main() { print(-(-5)); }", "5\n" },
            { "void main() { print(-(5 + 3)); }", "-8\n" },
            { "void main() { 2 + 3; print(6); }", "6\n" },
            { "void main() { 7 + 3; }", "" },
            { "void main() { print(1 + 2 * 3 - 4 / 2); }", "5\n" },
            { "void main() { print(10 + 7 * (2 * 3 + 4) + 5 + -5); }", "80\n" },
        };
    }

    public static TheoryData<string, string, string> GetProgramWithInputData()
    {
        return new TheoryData<string, string, string>
        {
            { "void main() { print(readInt()); }", "42", "42\n" },
            { "void main() { print(readInt()); }", "-4", "-4\n" },
            { "void main() { print(readInt() + readInt()); }", "2 3", "5\n" },
            { "void main() { print(readInt() + readInt() + readInt()); }", "2 3 7", "12\n" },
            { "void main() { print(readInt() - readInt()); }", "  10 \n\n 3 ", "7\n" },
            { "void main() { print(max(readInt(), readInt())); }", "4 9", "9\n" },
            { "void main() { print(-readInt()); }", "5", "-5\n" },
            { "void main() { print(readInt() + readInt()); print(max(readInt(), readInt())); }", "17 5 3 9", "22\n9\n" },
            { "void main() { readInt(); print(1); }", "5", "1\n" },
            { "void main() { print(readInt()); print(readInt()); }", "1\n2\n", "1\n2\n" },
        };
    }

    public static string Run(string source, string input = "")
    {
        using StringWriter output = new StringWriter();
        using StringReader reader = new StringReader(input);

        InterpreterFacade.Run(source, reader, output);

        return output.ToString().Replace("\r\n", "\n");
    }
}