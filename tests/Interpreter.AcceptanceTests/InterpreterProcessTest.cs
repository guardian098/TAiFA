using System.Diagnostics;

namespace Interpreter.AcceptanceTests;

public class InterpreterProcessTest
{
    private const int TimeoutMilliseconds = 30000;

    [Fact]
    public void ValidProgramPrintsToStdoutAndReturnsZero()
    {
        (int exitCode, string stdout, string stderr) = RunSource("void main() { print(42); }");

        Assert.Equal(0, exitCode);
        Assert.Equal("42\n", stdout);
        Assert.Empty(stderr);
    }

    [Fact]
    public void ProgramReadsIntegerFromStdin()
    {
        (int exitCode, string stdout, string stderr) = RunSource(
            "void main() { print(readInt() + readInt()); }",
            "2 3");

        Assert.Equal(0, exitCode);
        Assert.Equal("5\n", stdout);
        Assert.Empty(stderr);
    }

    [Theory]
    [MemberData(nameof(GetParseErrorProgramData))]
    public void ParseErrorsProduceNoOutput(string source, string expectedMessage)
    {
        (int exitCode, string stdout, string stderr) = RunSource(source);

        Assert.Equal(1, exitCode);
        Assert.Empty(stdout);
        Assert.Contains(expectedMessage, stderr);
    }

    [Theory]
    [MemberData(nameof(GetInputErrorData))]
    public void InputErrorsReportRuntimeErrorAndKeepOutput(string stdin)
    {
        (int exitCode, string stdout, string stderr) = RunSource(
            "void main() { print(1); print(readInt()); }",
            stdin);

        Assert.Equal(1, exitCode);
        Assert.Equal("1\n", stdout);
        Assert.Contains("Runtime error", stderr);
    }

    [Fact]
    public void OutputPrintedBeforeRuntimeErrorIsKept()
    {
        (int exitCode, string stdout, string stderr) = RunSource("void main() { print(1); print(10 / 0); }");

        Assert.Equal(1, exitCode);
        Assert.Equal("1\n", stdout);
        Assert.Contains("Runtime error", stderr);
    }

    [Fact]
    public void MissingArgumentReturnsNonZeroExitCode()
    {
        (int exitCode, string stdout, string stderr) = RunInterpreter(string.Empty);

        Assert.Equal(1, exitCode);
        Assert.Empty(stdout);
        Assert.Contains("Usage", stderr);
    }

    [Fact]
    public void MissingFileReturnsNonZeroExitCode()
    {
        string path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() + ".ppp");

        (int exitCode, string stdout, string stderr) = RunInterpreter(string.Empty, path);

        Assert.Equal(1, exitCode);
        Assert.Empty(stdout);
        Assert.Contains("not found", stderr);
    }

    public static TheoryData<string, string> GetParseErrorProgramData()
    {
        return new TheoryData<string, string>
        {
            { "void main() { print(1); print(2147483648); }", "Lexical error" },
            { "void main() { print(1); print(1; }", "Syntax error" },
            { "void main() { print(1); foo(1); }", "Syntax error" },
            { "void main() { print(1); sqrt(); }", "Syntax error" },
        };
    }

    public static TheoryData<string> GetInputErrorData()
    {
        return new TheoryData<string>
        {
            { string.Empty },
            { "abc" },
        };
    }

    private static (int ExitCode, string StdOut, string StdErr) RunSource(string source, string stdin = "")
    {
        string path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() + ".ppp");
        File.WriteAllText(path, source);

        try
        {
            return RunInterpreter(stdin, path);
        }
        finally
        {
            File.Delete(path);
        }
    }

    private static (int ExitCode, string StdOut, string StdErr) RunInterpreter(string stdin, params string[] args)
    {
        ProcessStartInfo info = new ProcessStartInfo("dotnet")
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };

        info.ArgumentList.Add(Path.Combine(AppContext.BaseDirectory, "interpreter.dll"));
        foreach (string arg in args)
        {
            info.ArgumentList.Add(arg);
        }

        using Process process = Process.Start(info)
            ?? throw new InvalidOperationException("Failed to start interpreter process.");

        Task<string> stdoutTask = process.StandardOutput.ReadToEndAsync();
        Task<string> stderrTask = process.StandardError.ReadToEndAsync();

        try
        {
            process.StandardInput.Write(stdin);
            process.StandardInput.Close();
        }
        catch (IOException)
        {
            // Интерпретатор мог завершиться, не дочитав ввод (например, из-за ошибки разбора).
        }

        if (!process.WaitForExit(TimeoutMilliseconds))
        {
            process.Kill(entireProcessTree: true);
            throw new TimeoutException("Interpreter process did not finish in time.");
        }

        process.WaitForExit();

        string stdout = stdoutTask.Result.Replace("\r\n", "\n");
        string stderr = stderrTask.Result;

        return (process.ExitCode, stdout, stderr);
    }
}