using System.Text;

namespace Interpreter.AcceptanceTests;

public class InterpreterFacadeTest
{
    private const string ValidProgram = "void main() { }";

    [Fact]
    public void RunFileExecutesProgramFromFile()
    {
        string path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() + ".ppp");
        File.WriteAllText(
            path,
            "/* Проверка UTF-8 */\r\nvoid main()\r\n{\r\n    print(2 + 3);\r\n}",
            new UTF8Encoding(false));

        try
        {
            using StringReader input = new StringReader(string.Empty);
            using StringWriter output = new StringWriter();

            InterpreterFacade.RunFile(path, input, output);

            Assert.Equal("5\n", output.ToString().Replace("\r\n", "\n"));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void RunRejectsNullSource()
    {
        using StringReader input = new StringReader(string.Empty);
        using StringWriter output = new StringWriter();

        Assert.Throws<ArgumentNullException>(() => InterpreterFacade.Run(null!, input, output));
    }

    [Fact]
    public void RunRejectsNullInput()
    {
        using StringWriter output = new StringWriter();

        Assert.Throws<ArgumentNullException>(() => InterpreterFacade.Run(ValidProgram, null!, output));
    }

    [Fact]
    public void RunRejectsNullOutput()
    {
        using StringReader input = new StringReader(string.Empty);

        Assert.Throws<ArgumentNullException>(() => InterpreterFacade.Run(ValidProgram, input, null!));
    }

    [Fact]
    public void RunFileRejectsNullPath()
    {
        using StringReader input = new StringReader(string.Empty);
        using StringWriter output = new StringWriter();

        Assert.Throws<ArgumentNullException>(() => InterpreterFacade.RunFile(null!, input, output));
    }

    [Fact]
    public void RunFileRejectsNullInput()
    {
        using StringWriter output = new StringWriter();

        Assert.Throws<ArgumentNullException>(() => InterpreterFacade.RunFile("program.ppp", null!, output));
    }

    [Fact]
    public void RunFileRejectsNullOutput()
    {
        using StringReader input = new StringReader(string.Empty);

        Assert.Throws<ArgumentNullException>(() => InterpreterFacade.RunFile("program.ppp", input, null!));
    }
}