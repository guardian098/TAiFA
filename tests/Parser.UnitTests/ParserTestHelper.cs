using Lexems;

namespace Parser.UnitTests;

internal static class ParserTestHelper
{
    public static Ast.Program Parse(string code)
    {
        return new Parser(Lexer.Tokenize(code)).ParseProgram();
    }

    public static string Format(string code)
    {
        return new AstFormatter().Format(Parse(code));
    }
}