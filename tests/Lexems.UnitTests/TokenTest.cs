using Lexems;

namespace Lexems.UnitTests;

public class TokenTest
{
    [Fact]
    public void TokenIsNotEqualToNull()
    {
        Token token = new Token(TokenType.Identifier, "x");

        Assert.False(token.Equals((Token?)null));
    }

    [Fact]
    public void TokenEqualsObjectComparesTypeAndValue()
    {
        Token token = new Token(TokenType.IntLiteral, 1);

        Assert.True(token.Equals((object)new Token(TokenType.IntLiteral, 1)));
        Assert.False(token.Equals((object)new Token(TokenType.IntLiteral, 2)));
    }

    [Fact]
    public void EqualTokensHaveSameHashCode()
    {
        Token first = new Token(TokenType.Identifier, "x");
        Token second = new Token(TokenType.Identifier, "x");

        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void TokenWithoutValuePrintsTypeName()
    {
        Token token = new Token(TokenType.EndOfFile);

        Assert.Equal("EndOfFile", token.ToString());
    }

    [Fact]
    public void TokenValueIsNotEqualToNull()
    {
        TokenValue value = new TokenValue("x");

        Assert.False(value.Equals((TokenValue?)null));
    }

    [Fact]
    public void EqualTokenValuesHaveSameHashCode()
    {
        TokenValue first = new TokenValue(7);
        TokenValue second = new TokenValue(7);

        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }
}