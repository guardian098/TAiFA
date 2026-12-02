using Lexems;
using Parser;
using VirtualMachine;
using VmCodegen;

namespace Interpreter;

public static class InterpreterFacade
{
    public static void Run(string source, TextReader input, TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(output);

        RunTokens(Lexer.Tokenize(source), input, output);
    }

    public static void RunFile(string path, TextReader input, TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(output);

        RunTokens(Lexer.TokenizeFile(path), input, output);
    }

    private static void RunTokens(IReadOnlyList<Token> tokens, TextReader input, TextWriter output)
    {
        Ast.Program program = new Parser.Parser(tokens).ParseProgram();
        IReadOnlyList<Instruction> instructions = new CodeGenerator().Generate(program);
        new VirtualMachine.VirtualMachine(instructions, output, input).Run();
    }
}