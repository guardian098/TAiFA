namespace Parser.UnitTests;

public class ParserInputTest
{
    [Theory]
    [MemberData(nameof(GetReadIntData))]
    public void CanParseReadInt(string code, string expected)
    {
        Assert.Equal(expected, ParserTestHelper.Format(code));
    }

    [Theory]
    [MemberData(nameof(GetReadIntErrorsData))]
    public void CanReportReadIntErrors(string code)
    {
        Assert.Throws<ParserException>(() => ParserTestHelper.Format(code));
    }

    public static TheoryData<string> GetReadIntErrorsData()
    {
        return new TheoryData<string>
        {
            { "void main() { readInt; }" },
            { "void main() { readInt(; }" },
            { "void main() { readInt(); " },
            { "void main() { readInt(1); }" },
            { "void main() { readInt() }" },
            { "void main() { print(readInt(); }" },
            { "void main() { readint(); }" },
        };
    }

    public static TheoryData<string, string> GetReadIntData()
    {
        return new TheoryData<string, string>
        {
            { "void main() { print(readInt()); }", "(func main {(print (readInt))})" },
            { "void main() { readInt(); }", "(func main {(expr (readInt))})" },
            { "void main() { print(readInt() + readInt() * 2); }", "(func main {(print (+ (readInt) (* (readInt) 2)))})" },
            { "void main() { -readInt(); }", "(func main {(expr (- (readInt)))})" },
            { "void main() { min(readInt(), 5); }", "(func main {(expr (min (readInt) 5))})" },
            { "void main() { abs(readInt()); }", "(func main {(expr (abs (readInt)))})" },
        };
    }
}