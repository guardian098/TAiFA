using Lexems;

namespace Lexems.UnitTests;

public class LexerExceptionTest
{
    [Fact]
    public void DefaultConstructorCreatesExceptionWithMessage()
    {
        Assert.NotEmpty(new LexerException().Message);
    }

    [Fact]
    public void InnerConstructorStoresInnerException()
    {
        InvalidOperationException inner = new InvalidOperationException("inner");

        LexerException exception = new LexerException("message", inner);

        Assert.Same(inner, exception.InnerException);
    }
}