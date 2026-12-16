namespace Parser.UnitTests;

public class ParserTest
{
    [Theory]
    [MemberData(nameof(GetValidProgramStructureData))]
    public void CanParseValidProgramStructure(string code, string expected)
    {
        Assert.Equal(expected, ParserTestHelper.Format(code));
    }

    [Theory]
    [MemberData(nameof(GetInvalidProgramStructureData))]
    public void CanReportProgramStructureErrors(string code)
    {
        Assert.Throws<ParserException>(() => ParserTestHelper.Format(code));
    }

    [Theory]
    [MemberData(nameof(GetValidStatementsData))]
    public void CanParseValidStatements(string code, string expected)
    {
        Assert.Equal(expected, ParserTestHelper.Format(code));
    }

    [Theory]
    [MemberData(nameof(GetInvalidStatementsData))]
    public void CanReportStatementErrors(string code)
    {
        Assert.Throws<ParserException>(() => ParserTestHelper.Format(code));
    }

    [Theory]
    [MemberData(nameof(GetArithmeticExpressionsData))]
    public void CanParseArithmeticExpressions(string code, string expected)
    {
        Assert.Equal(expected, ParserTestHelper.Format(code));
    }

    [Theory]
    [MemberData(nameof(GetUnaryOperatorsData))]
    public void CanParseUnaryOperators(string code, string expected)
    {
        Assert.Equal(expected, ParserTestHelper.Format(code));
    }

    [Theory]
    [MemberData(nameof(GetBuiltinFunctionsData))]
    public void CanParseBuiltinFunctions(string code, string expected)
    {
        Assert.Equal(expected, ParserTestHelper.Format(code));
    }

    [Theory]
    [MemberData(nameof(GetInvalidBuiltinFunctionsData))]
    public void CanReportBuiltinFunctionErrors(string code)
    {
        Assert.Throws<ParserException>(() => ParserTestHelper.Format(code));
    }

    public static TheoryData<string, string> GetValidProgramStructureData()
    {
        return new TheoryData<string, string>
        {
            { "void main() { }", "(func main {})" },
        };
    }

    public static TheoryData<string> GetInvalidProgramStructureData()
    {
        return new TheoryData<string>
        {
            { "main() {}" },
            { "void main() { print(1);" },
            { "void main() print(1);" },
            { "int main() { }" },
            { "void main() { } void main() { }" },
        };
    }

    public static TheoryData<string, string> GetValidStatementsData()
    {
        return new TheoryData<string, string>
        {
            { "void main() { print(42); }", "(func main {(print 42)})" },
            { "void main() { print(2147483647); }", "(func main {(print 2147483647)})" },
            { "void main() { print(2 + 3); }", "(func main {(print (+ 2 3))})" },
            { "void main() { 7 + 3; }", "(func main {(expr (+ 7 3))})" },
            { "void main() { print(1); print(2); }", "(func main {(print 1)(print 2)})" },
            { "void main() { int value = 2; value = value + 3; return; }", "(func main {(var value 2)(= value (+ value 3))(return)})" },
            { "void main() { int value; }", "(func main {(var value)})" },
            { "void main() { { } }", "(func main {{}})" },
        };
    }

    public static TheoryData<string> GetInvalidStatementsData()
    {
        return new TheoryData<string>
        {
            { "void main() { print(1) }" },
            { "void main() { print 1); }" },
            { "void main() { print(1; }" },
            { "void main() { print(); }" },
        };
    }

    public static TheoryData<string, string> GetArithmeticExpressionsData()
    {
        return new TheoryData<string, string>
        {
            { "void main() { 1 + 2; }", "(func main {(expr (+ 1 2))})" },
            { "void main() { 5 - 3; }", "(func main {(expr (- 5 3))})" },
            { "void main() { 3 * 4; }", "(func main {(expr (* 3 4))})" },
            { "void main() { 20 / 5; }", "(func main {(expr (/ 20 5))})" },
            { "void main() { 17 % 5; }", "(func main {(expr (% 17 5))})" },
            { "void main() { 10 + 2 * 5; }", "(func main {(expr (+ 10 (* 2 5)))})" },
            { "void main() { (10 + 2) * 5; }", "(func main {(expr (* (+ 10 2) 5))})" },
            { "void main() { 10 - 3 - 2; }", "(func main {(expr (- (- 10 3) 2))})" },
            { "void main() { 100 / 10 / 2; }", "(func main {(expr (/ (/ 100 10) 2))})" },
            { "void main() { 1 + 2 * 3 - 4 / 2; }", "(func main {(expr (- (+ 1 (* 2 3)) (/ 4 2)))})" },
        };
    }

    public static TheoryData<string, string> GetUnaryOperatorsData()
    {
        return new TheoryData<string, string>
        {
            { "void main() { -5; }", "(func main {(expr (- 5))})" },
            { "void main() { +5; }", "(func main {(expr (+ 5))})" },
            { "void main() { - -5; }", "(func main {(expr (- (- 5)))})" },
            { "void main() { -(-5); }", "(func main {(expr (- (- 5)))})" },
            { "void main() { -(5 + 3); }", "(func main {(expr (- (+ 5 3)))})" },
            { "void main() { -sqrt(16); }", "(func main {(expr (- (sqrt 16)))})" },
            { "void main() { +-5; }", "(func main {(expr (+ (- 5)))})" },
            { "void main() { -+5; }", "(func main {(expr (- (+ 5)))})" },
        };
    }

    public static TheoryData<string, string> GetBuiltinFunctionsData()
    {
        return new TheoryData<string, string>
        {
            { "void main() { sqrt(16); }", "(func main {(expr (sqrt 16))})" },
            { "void main() { abs(-5); }", "(func main {(expr (abs (- 5)))})" },
            { "void main() { min(3, 5); }", "(func main {(expr (min 3 5))})" },
            { "void main() { max(3, 5); }", "(func main {(expr (max 3 5))})" },
            { "void main() { max(9, 2, 7, 4); }", "(func main {(expr (max 9 2 7 4))})" },
            { "void main() { min(42); max(42); }", "(func main {(expr (min 42))(expr (max 42))})" },
            { "void main() { min(sqrt(16), abs(-5)); }", "(func main {(expr (min (sqrt 16) (abs (- 5))))})" },
            { "void main() { sqrt(16) + 1; }", "(func main {(expr (+ (sqrt 16) 1))})" },
        };
    }

    public static TheoryData<string> GetInvalidBuiltinFunctionsData()
    {
        return new TheoryData<string>
        {
            { "void main() { sqrt 16); }" },
            { "void main() { min(3 5); }" },
            { "void main() { sqrt(16; }" },
            { "void main() { abs(1, 2); }" },
            { "void main() { min(); }" },
            { "void main() { max(); }" },
        };
    }
}