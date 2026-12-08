using VirtualMachine;

namespace VirtualMachine.UnitTests;

public class VirtualMachineFunctionTest
{
    [Fact]
    public void StoresAndLoadsLocalVariables()
    {
        List<Instruction> instructions = new List<Instruction>
        {
            new Instruction(OpCode.Push, 5),
            new Instruction(OpCode.Store, 0),
            new Instruction(OpCode.Load, 0),
            new Instruction(OpCode.Print),
        };
        using StringWriter output = new StringWriter();

        new VirtualMachine(instructions, output).Run();

        Assert.Equal("5" + Environment.NewLine, output.ToString());
    }

    [Fact]
    public void FunctionCallCreatesFrameAndRestoresCallerLocals()
    {
        List<Instruction> instructions = new List<Instruction>
        {
            new Instruction(OpCode.Push, 5),
            new Instruction(OpCode.Store, 0),
            new Instruction(OpCode.Push, 7),
            new Instruction(OpCode.Call, 8, 1, 1),
            new Instruction(OpCode.Print),
            new Instruction(OpCode.Load, 0),
            new Instruction(OpCode.Print),
            new Instruction(OpCode.Halt),
            new Instruction(OpCode.Load, 0),
            new Instruction(OpCode.Push, 1),
            new Instruction(OpCode.Add),
            new Instruction(OpCode.Return),
        };
        using StringWriter output = new StringWriter();

        new VirtualMachine(instructions, output).Run();

        Assert.Equal("8" + Environment.NewLine + "5" + Environment.NewLine, output.ToString());
    }

    [Fact]
    public void SupportsNestedFunctionCalls()
    {
        List<Instruction> instructions = new List<Instruction>
        {
            new Instruction(OpCode.Push, 5),
            new Instruction(OpCode.Call, 4, 1, 1),
            new Instruction(OpCode.Print),
            new Instruction(OpCode.Halt),
            new Instruction(OpCode.Load, 0),
            new Instruction(OpCode.Call, 8, 1, 1),
            new Instruction(OpCode.Return),
            new Instruction(OpCode.Halt),
            new Instruction(OpCode.Load, 0),
            new Instruction(OpCode.Push, 1),
            new Instruction(OpCode.Add),
            new Instruction(OpCode.Return),
        };
        using StringWriter output = new StringWriter();

        new VirtualMachine(instructions, output).Run();

        Assert.Equal("6" + Environment.NewLine, output.ToString());
    }

    [Fact]
    public void PreservesCallerExpressionStackAcrossFunctionCall()
    {
        List<Instruction> instructions = new List<Instruction>
        {
            new Instruction(OpCode.Push, 10),
            new Instruction(OpCode.Push, 5),
            new Instruction(OpCode.Call, 7, 1, 1),
            new Instruction(OpCode.Add),
            new Instruction(OpCode.Print),
            new Instruction(OpCode.Halt),
            new Instruction(OpCode.Halt),
            new Instruction(OpCode.Load, 0),
            new Instruction(OpCode.Push, 1),
            new Instruction(OpCode.Add),
            new Instruction(OpCode.Return),
        };
        using StringWriter output = new StringWriter();

        new VirtualMachine(instructions, output).Run();

        Assert.Equal("16" + Environment.NewLine, output.ToString());
    }

    [Fact]
    public void ReturnWithoutCallFrameTerminatesTopLevelProgram()
    {
        List<Instruction> instructions = new List<Instruction>
        {
            new Instruction(OpCode.Push, 42),
            new Instruction(OpCode.Return),
            new Instruction(OpCode.Push, 1),
            new Instruction(OpCode.Print),
        };
        using StringWriter output = new StringWriter();

        new VirtualMachine(instructions, output).Run();

        Assert.Empty(output.ToString());
    }

    [Fact]
    public void RejectsNegativeLocalSlot()
    {
        List<Instruction> instructions = new List<Instruction>
        {
            new Instruction(OpCode.Load, -1),
        };

        VirtualMachineException exception = Assert.Throws<VirtualMachineException>(
            () => new VirtualMachine(instructions).Run());

        Assert.Contains("Invalid local variable slot", exception.Message);
    }

    [Fact]
    public void RejectsNegativeLocalSlotWhenStoring()
    {
        List<Instruction> instructions = new List<Instruction>
        {
            new Instruction(OpCode.Push, 1),
            new Instruction(OpCode.Store, -1),
        };

        VirtualMachineException exception = Assert.Throws<VirtualMachineException>(
            () => new VirtualMachine(instructions).Run());

        Assert.Contains("Invalid local variable slot", exception.Message);
    }
}