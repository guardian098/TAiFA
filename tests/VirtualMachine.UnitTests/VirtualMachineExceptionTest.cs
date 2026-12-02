using VirtualMachine;

namespace VirtualMachine.UnitTests;

public class VirtualMachineExceptionTest
{
    [Fact]
    public void DefaultConstructorCreatesExceptionWithMessage()
    {
        Assert.NotEmpty(new VirtualMachineException().Message);
    }

    [Fact]
    public void InnerConstructorStoresInnerException()
    {
        InvalidOperationException inner = new InvalidOperationException("inner");

        VirtualMachineException exception = new VirtualMachineException("message", inner);

        Assert.Same(inner, exception.InnerException);
    }
}