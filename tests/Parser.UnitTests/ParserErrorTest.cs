using Lexems;

namespace Parser.UnitTests;

public class ParserErrorTest
{
    [Theory]
    [MemberData(nameof(GetSyntaxErrorsData))]
    public void CanReportSyntaxErrors(string code)
    {
        ParserException exception = Assert.Throws<ParserException>(() => ParserTestHelper.Parse(code));

        Assert.NotEmpty(exception.Message);
        Assert.DoesNotContain("Syntax error", exception.Message);
    }

    [Fact]
    public void ReportsUnknownFunctionName()
    {
        ParserException exception = Assert.Throws<ParserException>(() => ParserTestHelper.Parse("void main() { foo(1); }"));
        Assert.Contains("foo", exception.Message);
    }

    [Theory]
    [MemberData(nameof(GetLexicalErrorsData))]
    public void CanReportLexicalErrors(string code)
    {
        LexerException exception = Assert.Throws<LexerException>(() => ParserTestHelper.Parse(code));
        Assert.Contains("Invalid lexeme", exception.Message);
        Assert.DoesNotContain("Lexical error", exception.Message);
    }

    [Fact]
    public void RejectsEmptyTokenList()
    {
        Assert.Throws<ParserException>(() => new Parser(new List<Token>()));
    }

    [Fact]
    public void RejectsNullTokenList()
    {
        Assert.Throws<ArgumentNullException>(() => new Parser(null!));
    }

    public static TheoryData<string> GetSyntaxErrorsData()
    {
        return new TheoryData<string>
        {
            { "" },
            { "void foo() { }" },
            { "void main(1) { }" },
            { "void main() {" },
            { "void main() { } 1" },
            { "void main() { print; }" },
            { "void main() { 1 + ; }" },
            { "void main() { 1 2; }" },
            { "void main() { (1; }" },
            { "void main() { print(1 2); }" },
            { "void main() { print(sqrt()); }" },
            { "void main() { min(1, 2, 3); }" },
            { "void main() { 1 * / 2; }" },
            { "void main() { print(; }" },
            { "void main() { 7 + 3 }" },
            { "void main() { ;; }" },
            { "void main() { { } }" },
            { "void main() { x; }" },
            { "void main() { Print(1); }" },
        };
    }

    public static TheoryData<string> GetLexicalErrorsData()
    {
        return new TheoryData<string>
        {
            { "void main() { print(2147483648); }" },
            { "void main() { print(123abc); }" },
            { "void main() { print(1 @ 2); }" },
        };
    }
}