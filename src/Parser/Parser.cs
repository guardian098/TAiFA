using System.Globalization;

using Ast;

using Lexems;

namespace Parser;

public sealed class Parser
{
    private static readonly Dictionary<string, int> BuiltinArities = new Dictionary<string, int>
    {
        { "sqrt", 1 },
        { "abs", 1 },
        { "min", -1 },
        { "max", -1 },
        { "readInt", 0 },
    };

    private readonly IReadOnlyList<Token> _tokens;
    private int _index;

    private Token _current;

    public Parser(IReadOnlyList<Token> tokens)
    {
        ArgumentNullException.ThrowIfNull(tokens);

        if (tokens.Count == 0)
        {
            throw new ParserException("Token list cannot be empty.");
        }

        foreach (Token token in tokens)
        {
            if (token.Type == TokenType.Error)
            {
                throw new LexerException($"Invalid lexeme '{token.Value}'.");
            }
        }

        _tokens = tokens;
        _index = 0;
        _current = _tokens[_index];
    }

    /// <summary>
    /// Разбирает программу и строит её AST.
    /// Правило:
    ///     program = main_function, EOF ;
    /// </summary>
    public Program ParseProgram()
    {
        List<Declaration> declarations = new List<Declaration>
        {
            ParseMainFunction(),
        };

        Match(TokenType.EndOfFile);

        return new Program(declarations);
    }

    /// <summary>
    /// Разбирает главную функцию.
    /// Правило:
    ///     main_function = "void", "main", "(", ")", block ;
    /// </summary>
    private FunctionDeclaration ParseMainFunction()
    {
        Match(TokenType.VoidKeyword);

        Token mainToken = Match(TokenType.Identifier);
        if (mainToken.Value?.ToString() != "main")
        {
            throw new ParserException($"Unexpected identifier '{mainToken.Value}' where expected 'main'");
        }

        Match(TokenType.LeftParenthesis);
        Match(TokenType.RightParenthesis);

        return new FunctionDeclaration("main", ParseBlock());
    }

    /// <summary>
    /// Разбирает блок инструкций.
    /// Правило:
    ///     block = "{", { statement }, "}" ;
    /// </summary>
    private BlockStatement ParseBlock()
    {
        Match(TokenType.LeftBrace);

        List<Statement> statements = new List<Statement>();
        while (_current.Type != TokenType.RightBrace && _current.Type != TokenType.EndOfFile)
        {
            statements.Add(ParseStatement());
        }

        Match(TokenType.RightBrace);

        return new BlockStatement(statements);
    }

    /// <summary>
    /// Разбирает инструкцию.
    /// Правило:
    ///     statement = print_statement | expression_statement ;
    /// </summary>
    private Statement ParseStatement()
    {
        if (IsIdentifier("print"))
        {
            return ParsePrintStatement();
        }

        return ParseExpressionStatement();
    }

    /// <summary>
    /// Разбирает инструкцию вывода.
    /// Правило:
    ///     print_statement = "print", "(", expression, ")", ";" ;
    /// </summary>
    private PrintStatement ParsePrintStatement()
    {
        Advance();
        Match(TokenType.LeftParenthesis);
        Expression value = ParseExpression();
        Match(TokenType.RightParenthesis);
        Match(TokenType.Semicolon);

        return new PrintStatement(value);
    }

    /// <summary>
    /// Разбирает инструкцию-выражение.
    /// Правило:
    ///     expression_statement = expression, ";" ;
    /// </summary>
    private ExpressionStatement ParseExpressionStatement()
    {
        Expression expression = ParseExpression();
        Match(TokenType.Semicolon);

        return new ExpressionStatement(expression);
    }

    /// <summary>
    /// Разбирает выражение.
    /// Правило:
    ///     expression = additive_expression ;
    /// </summary>
    private Expression ParseExpression()
    {
        return ParseAdditiveExpression();
    }

    /// <summary>
    /// Разбирает операторы сложения и вычитания.
    /// Правило:
    ///     additive_expression = multiplicative_expression,
    ///         { ( "+" | "-" ), multiplicative_expression } ;
    /// </summary>
    private Expression ParseAdditiveExpression()
    {
        Expression left = ParseMultiplicativeExpression();

        while (true)
        {
            switch (_current.Type)
            {
                case TokenType.Plus:
                    Advance();
                    left = new BinaryExpression(BinaryOperator.Add, left, ParseMultiplicativeExpression());
                    break;

                case TokenType.Minus:
                    Advance();
                    left = new BinaryExpression(BinaryOperator.Subtract, left, ParseMultiplicativeExpression());
                    break;

                default:
                    return left;
            }
        }
    }

    /// <summary>
    /// Разбирает операторы умножения, деления и взятия остатка.
    /// Правило:
    ///     multiplicative_expression = unary_expression,
    ///         { ( "*" | "/" | "%" ), unary_expression } ;
    /// </summary>
    private Expression ParseMultiplicativeExpression()
    {
        Expression left = ParseUnaryExpression();

        while (true)
        {
            switch (_current.Type)
            {
                case TokenType.Star:
                    Advance();
                    left = new BinaryExpression(BinaryOperator.Multiply, left, ParseUnaryExpression());
                    break;

                case TokenType.Slash:
                    Advance();
                    left = new BinaryExpression(BinaryOperator.Divide, left, ParseUnaryExpression());
                    break;

                case TokenType.Percent:
                    Advance();
                    left = new BinaryExpression(BinaryOperator.Modulo, left, ParseUnaryExpression());
                    break;

                default:
                    return left;
            }
        }
    }

    /// <summary>
    /// Разбирает унарный плюс и минус.
    /// Правило:
    ///     unary_expression = ( "+" | "-" ), unary_expression
    ///         | primary_expression ;
    /// </summary>
    private Expression ParseUnaryExpression()
    {
        switch (_current.Type)
        {
            case TokenType.Plus:
                Advance();
                return new UnaryExpression(UnaryOperator.Plus, ParseUnaryExpression());

            case TokenType.Minus:
                Advance();
                return new UnaryExpression(UnaryOperator.Minus, ParseUnaryExpression());

            default:
                return ParsePrimaryExpression();
        }
    }

    /// <summary>
    /// Разбирает элементарные выражения.
    /// Правило:
    ///     primary_expression = integer_literal
    ///         | "(", expression, ")"
    ///         | sqrt_call | abs_call | min_call | max_call | read_int_call ;
    /// </summary>
    private Expression ParsePrimaryExpression()
    {
        switch (_current.Type)
        {
            case TokenType.IntLiteral:
                {
                    int value = (int)_current.Value!.Value;
                    Advance();
                    return new IntLiteralExpression(value);
                }

            case TokenType.LeftParenthesis:
                {
                    Advance();
                    Expression expression = ParseExpression();
                    Match(TokenType.RightParenthesis);
                    return expression;
                }

            case TokenType.Identifier:
                return ParseCallExpression();

            default:
                throw new ParserException(
                    $"Unexpected lexeme {_current} where expected IntLiteral, LeftParenthesis or Identifier");
        }
    }

    /// <summary>
    /// Разбирает вызов встроенной функции.
    /// Правила:
    ///     sqrt_call = "sqrt", "(", expression, ")" ;
    ///     abs_call = "abs", "(", expression, ")" ;
    ///     min_call = "min", "(", expression, ",", expression, ")" ;
    ///     max_call = "max", "(", expression, ",", expression, ")" ;
    ///     read_int_call = "readInt", "(", ")" ;
    /// Имя функции и число аргументов проверяются по таблице встроенных функций.
    /// </summary>
    private CallExpression ParseCallExpression()
    {
        Token identifier = Match(TokenType.Identifier);
        string name = identifier.Value!.ToString();

        if (!BuiltinArities.TryGetValue(name, out int expectedCount))
        {
            throw new ParserException($"Unknown function '{name}'.");
        }

        Match(TokenType.LeftParenthesis);

        List<Expression> arguments = new List<Expression>();
        if (_current.Type != TokenType.RightParenthesis)
        {
            arguments.Add(ParseExpression());

            while (_current.Type == TokenType.Comma)
            {
                Advance();
                arguments.Add(ParseExpression());
            }
        }

        Match(TokenType.RightParenthesis);

        if (name is "min" or "max")
        {
            if (arguments.Count == 0)
            {
                throw new ParserException($"Function '{name}' expects at least one argument.");
            }
        }
        else if (arguments.Count != expectedCount)
        {
            throw new ParserException(
                $"Function '{name}' expects {expectedCount.ToString(CultureInfo.InvariantCulture)} argument(s) but got {arguments.Count.ToString(CultureInfo.InvariantCulture)}.");
        }

        return new CallExpression(name, arguments);
    }

    /// <summary>
    /// Проверяет, что текущая лексема — идентификатор с заданным именем.
    /// </summary>
    private bool IsIdentifier(string name)
    {
        return _current.Type == TokenType.Identifier && _current.Value?.ToString() == name;
    }

    /// <summary>
    /// Читает ожидаемую лексему либо бросает исключение, если встретит иную лексему.
    /// </summary>
    private Token Match(TokenType expected)
    {
        Token token = _current;
        if (token.Type != expected)
        {
            throw new ParserException($"Unexpected lexeme {token} where expected {expected}");
        }

        Advance();
        return token;
    }

    /// <summary>
    /// Переходит к следующему токену.
    /// </summary>
    private void Advance()
    {
        if (_index + 1 < _tokens.Count)
        {
            _index++;
            _current = _tokens[_index];
        }
    }
}