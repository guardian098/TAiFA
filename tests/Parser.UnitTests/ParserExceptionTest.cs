namespace Parser.UnitTests;

public class ParserExceptionTest
{
    [Fact]
    public void DefaultConstructorCreatesExceptionWithMessage()
    {
        Assert.NotEmpty(new ParserException().Message);
    }

    [Fact]
    public void InnerConstructorStoresInnerException()
    {
        InvalidOperationException inner = new InvalidOperationException("inner");

        ParserException exception = new ParserException("message", inner);

        Assert.Same(inner, exception.InnerException);
    }
}