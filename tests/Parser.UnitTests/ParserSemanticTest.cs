namespace Parser.UnitTests;

public class ParserSemanticTest
{
    [Theory]
    [MemberData(nameof(GetSemanticErrorsData))]
    public void RejectsSemanticallyInvalidPrograms(string source, string expectedMessagePart)
    {
        ParserException exception = Assert.Throws<ParserException>(() => ParserTestHelper.Parse(source));

        Assert.Contains(expectedMessagePart, exception.Message);
    }

    [Theory]
    [MemberData(nameof(GetValidSemanticProgramsData))]
    public void AcceptsProgramsWithValidNameResolutionAndScopes(string source)
    {
        Ast.Program program = ParserTestHelper.Parse(source);

        Assert.NotEmpty(program.Declarations);
    }

    public static TheoryData<string, string> GetSemanticErrorsData()
    {
        return new TheoryData<string, string>
        {
            { "void main() { print(value); }", "Undefined variable 'value'" },
            { "void main() { int value = value + 1; }", "Undefined variable 'value'" },
            { "void main() { value = 1; }", "Undefined variable 'value'" },
            { "void main() { { int value = 1; } print(value); }", "Undefined variable 'value'" },
            { "void main() { int value = 1; int value = 2; }", "already declared in this scope" },
            { "int identity(int value) { int value = 2; return value; } void main() { }", "already declared in this scope" },
            { "int identity(int value, int value) { return value; } void main() { }", "Parameter 'value' is declared more than once" },
            { "int calculate() { return; } void main() { }", "must return a value" },
            { "void announce() { return 1; } void main() { }", "cannot return a value" },
            { "void announce() { } void main() { print(announce()); }", "standalone expression statement" },
            { "void announce() { } void main() { announce() + 1; }", "standalone expression statement" },
            { "void announce() { } void main() { int value = announce(); }", "standalone expression statement" },
            { "void announce() { } void main() { int value = 0; value = announce(); }", "standalone expression statement" },
            { "void announce() { } int calculate() { return announce(); } void main() { }", "standalone expression statement" },
            { "void announce() { } void consume(int value) { } void main() { consume(announce()); }", "standalone expression statement" },
            { "void main() { print(unknown()); }", "Unknown function 'unknown'" },
            { "void helper() { main(); } void main() { }", "entry-point function 'main' cannot be called" },
            { "int add(int left, int right) { return left + right; } void main() { print(add(1)); }", "expects 2 argument" },
            { "void main() { sqrt(); }", "invalid number of arguments" },
            { "void main() { abs(1, 2); }", "invalid number of arguments" },
            { "void main() { min(); }", "invalid number of arguments" },
            { "void main() { max(); }", "invalid number of arguments" },
            { "void main() { readInt(1); }", "invalid number of arguments" },
            { "int sqrt(int value) { return value; } void main() { }", "Function name 'sqrt' is reserved" },
            { "void print() { } void main() { }", "Function name 'print' is reserved" },
            { "void main() { int print = 1; }", "reserved for the output statement" },
            { "void main(int value) { }", "must have signature 'void main()'" },
        };
    }

    public static TheoryData<string> GetValidSemanticProgramsData()
    {
        return new TheoryData<string>
        {
            { "void main() { int value = 5; { int value = value + 1; print(value); } print(value); }" },
            { "int amount() { return 7; } void main() { int amount = 3; print(amount); print(amount()); }" },
            { "void main() { int sqrt = 9; print(sqrt); print(sqrt(16)); }" },
            { "int later(int value) { return value + 1; } int earlier(int value) { return later(value); } void main() { print(earlier(4)); }" },
            { "void main() { { } }" },
        };
    }
}