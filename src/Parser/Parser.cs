using Ast;

using Lexems;

namespace Parser;

public sealed class Parser
{
    private static readonly Dictionary<string, int> BuiltinArities = new Dictionary<string, int>(StringComparer.Ordinal)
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
        _current = _tokens[0];
    }

    /// <summary>
    /// Разбирает всю программу: последовательность объявлений функций до конца файла.
    /// В программе обязательно должна присутствовать функция void main() без параметров.
    /// Правило: program = { function_declaration }, EOF ;
    /// </summary>
    public Program ParseProgram()
    {
        List<Declaration> declarations = new List<Declaration>();
        HashSet<string> declaredFunctions = new HashSet<string>(StringComparer.Ordinal);
        bool hasMain = false;

        while (_current.Type != TokenType.EndOfFile)
        {
            FunctionDeclaration function = ParseFunction();

            if (!declaredFunctions.Add(function.Name))
            {
                throw new ParserException($"Function '{function.Name}' is declared more than once.");
            }

            if (function.Name == Builtins.EntryPointName)
            {
                hasMain = true;
            }

            declarations.Add(function);
        }

        Match(TokenType.EndOfFile);

        if (!hasMain)
        {
            throw new ParserException($"Program must declare 'void {Builtins.EntryPointName}()'.");
        }

        Program program = new Program(declarations);
        ValidateProgram(program);
        return program;
    }

    /// <summary>
    /// Разбирает объявление пользовательской функции с параметрами и телом.
    /// </summary>
    private FunctionDeclaration ParseFunction()
    {
        FunctionReturnType returnType;

        if (_current.Type == TokenType.IntKeyword)
        {
            returnType = FunctionReturnType.Int;
            Advance();
        }
        else if (_current.Type == TokenType.VoidKeyword)
        {
            returnType = FunctionReturnType.Void;
            Advance();
        }
        else
        {
            throw new ParserException($"Unexpected lexeme {_current} where expected function return type.");
        }

        string name = Match(TokenType.Identifier).Value!.ToString();
        if (name == Builtins.Print || Builtins.Arities.ContainsKey(name))
        {
            throw new ParserException($"Function name '{name}' is reserved.");
        }

        Match(TokenType.LeftParenthesis);
        List<Parameter> parameters = new List<Parameter>();

        if (_current.Type != TokenType.RightParenthesis)
        {
            do
            {
                Match(TokenType.IntKeyword);
                string parameterName = Match(TokenType.Identifier).Value!.ToString();
                EnsureVariableNameIsAllowed(parameterName);
                parameters.Add(new Parameter(parameterName));

                if (_current.Type != TokenType.Comma)
                {
                    break;
                }

                Advance();
            }
            while (true);
        }

        Match(TokenType.RightParenthesis);

        if (name == "main" && (returnType != FunctionReturnType.Void || parameters.Count != 0))
        {
            throw new ParserException("The main function must have signature 'void main()'.");
        }

        if (parameters.Select(parameter => parameter.Name).Distinct(StringComparer.Ordinal).Count() != parameters.Count)
        {
            throw new ParserException($"Function '{name}' has duplicate parameter names.");
        }

        return new FunctionDeclaration(returnType, name, parameters, ParseBlock());
    }

    /// <summary>
    /// Разбирает блок — последовательность инструкций в фигурных скобках.
    /// Пустые блоки разрешены.
    /// </summary>
    private BlockStatement ParseBlock()
    {
        Match(TokenType.LeftBrace);
        List<Statement> statements = new List<Statement>();

        while (_current.Type is not TokenType.RightBrace and not TokenType.EndOfFile)
        {
            statements.Add(ParseStatement());
        }

        Match(TokenType.RightBrace);
        return new BlockStatement(statements);
    }

    /// <summary>
    /// Разбирает одну инструкцию: вложенный блок, print, объявление переменной,
    /// return, присваивание или выражение с завершающей точкой с запятой.
    /// </summary>
    private Statement ParseStatement()
    {
        if (_current.Type == TokenType.LeftBrace)
        {
            return ParseBlock();
        }

        if (IsIdentifier(Builtins.Print) && Peek(1).Type == TokenType.LeftParenthesis)
        {
            Advance();
            Match(TokenType.LeftParenthesis);
            Expression value = ParseExpression();
            Match(TokenType.RightParenthesis);
            Match(TokenType.Semicolon);
            return new PrintStatement(value);
        }

        if (_current.Type == TokenType.IntKeyword)
        {
            Advance();
            string name = Match(TokenType.Identifier).Value!.ToString();
            EnsureVariableNameIsAllowed(name);
            Expression? initializer = null;

            if (_current.Type == TokenType.Assign)
            {
                Advance();
                initializer = ParseExpression();
            }

            Match(TokenType.Semicolon);
            return new VariableDeclarationStatement(name, initializer);
        }

        if (_current.Type == TokenType.ReturnKeyword)
        {
            Advance();
            Expression? value = _current.Type == TokenType.Semicolon ? null : ParseExpression();
            Match(TokenType.Semicolon);
            return new ReturnStatement(value);
        }

        if (_current.Type == TokenType.Identifier && Peek(1).Type == TokenType.Assign)
        {
            string name = _current.Value!.ToString();
            Advance();
            Match(TokenType.Assign);
            Expression value = ParseExpression();
            Match(TokenType.Semicolon);
            return new AssignmentStatement(name, value);
        }

        Expression expression = ParseExpression();
        Match(TokenType.Semicolon);
        return new ExpressionStatement(expression);
    }

    /// <summary>
    /// Точка входа разбора выражения; выражения начинаются с уровня сложения и вычитания.
    /// Правило: expression = additive_expression ;
    /// </summary>
    private Expression ParseExpression()
    {
        return ParseAdditiveExpression();
    }

    /// <summary>
    /// Разбирает сложение и вычитание с левоассоциативным объединением операндов.
    /// </summary>
    private Expression ParseAdditiveExpression()
    {
        Expression left = ParseMultiplicativeExpression();

        while (_current.Type is TokenType.Plus or TokenType.Minus)
        {
            TokenType operation = _current.Type;
            Advance();

            left = new BinaryExpression(
                operation == TokenType.Plus ? BinaryOperator.Add : BinaryOperator.Subtract,
                left,
                ParseMultiplicativeExpression());
        }

        return left;
    }

    /// <summary>
    /// Разбирает умножение, деление и остаток от деления.
    /// </summary>
    private Expression ParseMultiplicativeExpression()
    {
        Expression left = ParseUnaryExpression();

        while (_current.Type is TokenType.Star or TokenType.Slash or TokenType.Percent)
        {
            TokenType operation = _current.Type;
            Advance();

            BinaryOperator op = operation switch
            {
                TokenType.Star => BinaryOperator.Multiply,
                TokenType.Slash => BinaryOperator.Divide,
                _ => BinaryOperator.Modulo,
            };

            left = new BinaryExpression(op, left, ParseUnaryExpression());
        }

        return left;
    }

    /// <summary>
    /// Разбирает унарный плюс и минус либо передаёт управление разбору первичного выражения.
    /// </summary>
    private Expression ParseUnaryExpression()
    {
        if (_current.Type == TokenType.Plus)
        {
            Advance();
            return new UnaryExpression(UnaryOperator.Plus, ParseUnaryExpression());
        }

        if (_current.Type == TokenType.Minus)
        {
            Advance();
            return new UnaryExpression(UnaryOperator.Minus, ParseUnaryExpression());
        }

        return ParsePrimaryExpression();
    }

    /// <summary>
    /// Разбирает литерал, выражение в скобках, переменную или вызов функции.
    /// Имена функций и переменных различаются по наличию списка аргументов.
    /// </summary>
    private Expression ParsePrimaryExpression()
    {
        if (_current.Type == TokenType.IntLiteral)
        {
            int value = (int)_current.Value!.Value;
            Advance();
            return new IntLiteralExpression(value);
        }

        if (_current.Type == TokenType.LeftParenthesis)
        {
            Advance();
            Expression value = ParseExpression();
            Match(TokenType.RightParenthesis);
            return value;
        }

        if (_current.Type != TokenType.Identifier)
        {
            throw new ParserException($"Unexpected lexeme {_current} where expected expression.");
        }

        string name = Match(TokenType.Identifier).Value!.ToString();

        if (_current.Type != TokenType.LeftParenthesis)
        {
            return new VariableExpression(name);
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
        return new CallExpression(name, arguments);
    }

    /// <summary>
    /// Выполняет семантическую проверку таблицы функций, областей видимости,
    /// типов возврата и вызовов встроенных и пользовательских функций.
    /// </summary>
    private static void ValidateProgram(Program program)
    {
        Dictionary<string, FunctionDeclaration> functions = program.Declarations
            .Cast<FunctionDeclaration>()
            .ToDictionary(function => function.Name, StringComparer.Ordinal);

        foreach (FunctionDeclaration function in functions.Values)
        {
            HashSet<string> parameters = new HashSet<string>(StringComparer.Ordinal);

            foreach (Parameter parameter in function.Parameters)
            {
                if (!parameters.Add(parameter.Name))
                {
                    throw new ParserException(
                        $"Parameter '{parameter.Name}' is declared more than once in function '{function.Name}'.");
                }
            }

            ValidateBlock(function.Body, parameters, functions, function.ReturnType, parameters);
        }
    }

    /// <summary>
    /// Проверяет инструкции блока и поддерживает лексические области видимости.
    /// Параметры передаются как имена, уже объявленные в области тела функции.
    /// </summary>
    private static void ValidateBlock(
        BlockStatement block,
        HashSet<string> outerVariables,
        IReadOnlyDictionary<string, FunctionDeclaration> functions,
        FunctionReturnType returnType,
        IEnumerable<string>? namesDeclaredInCurrentScope = null)
    {
        HashSet<string> variables = new HashSet<string>(outerVariables, StringComparer.Ordinal);
        HashSet<string> declaredHere = namesDeclaredInCurrentScope is null
            ? new HashSet<string>(StringComparer.Ordinal)
            : new HashSet<string>(namesDeclaredInCurrentScope, StringComparer.Ordinal);

        foreach (Statement statement in block.Statements)
        {
            switch (statement)
            {
                case BlockStatement nestedBlock:
                    ValidateBlock(nestedBlock, variables, functions, returnType);
                    break;

                case VariableDeclarationStatement declaration:
                    if (declaration.Initializer is not null)
                    {
                        ValidateExpression(declaration.Initializer, variables, functions);
                    }

                    if (!declaredHere.Add(declaration.Name))
                    {
                        throw new ParserException($"Variable '{declaration.Name}' is already declared in this scope.");
                    }

                    variables.Add(declaration.Name);
                    break;

                case AssignmentStatement assignment:
                    if (!variables.Contains(assignment.Name))
                    {
                        throw new ParserException($"Undefined variable '{assignment.Name}'.");
                    }

                    ValidateExpression(assignment.Value, variables, functions);
                    break;

                case PrintStatement print:
                    ValidateExpression(print.Value, variables, functions);
                    break;

                case ExpressionStatement expression:
                    ValidateExpression(expression.Expression, variables, functions, true);
                    break;

                case ReturnStatement returnStatement:
                    if (returnType == FunctionReturnType.Void && returnStatement.Value is not null)
                    {
                        throw new ParserException("A void function cannot return a value.");
                    }

                    if (returnType == FunctionReturnType.Int && returnStatement.Value is null)
                    {
                        throw new ParserException("An int function must return a value.");
                    }

                    if (returnStatement.Value is not null)
                    {
                        ValidateExpression(returnStatement.Value, variables, functions);
                    }

                    break;
            }
        }
    }

    /// <summary>
    /// Проверяет переменные, арность вызовов и использование void-функций.
    /// void-вызов разрешён только как самостоятельная инструкция-выражение.
    /// </summary>
    private static void ValidateExpression(
        Expression expression,
        HashSet<string> variables,
        IReadOnlyDictionary<string, FunctionDeclaration> functions,
        bool allowVoidResult = false)
    {
        switch (expression)
        {
            case VariableExpression variable:
                if (!variables.Contains(variable.Name))
                {
                    throw new ParserException($"Undefined variable '{variable.Name}'.");
                }

                break;

            case UnaryExpression unary:
                ValidateExpression(unary.Operand, variables, functions);
                break;

            case BinaryExpression binary:
                ValidateExpression(binary.Left, variables, functions);
                ValidateExpression(binary.Right, variables, functions);
                break;

            case CallExpression call:
                ValidateCall(call, variables, functions, allowVoidResult);
                break;
        }
    }

    private static void ValidateCall(
        CallExpression call,
        HashSet<string> variables,
        IReadOnlyDictionary<string, FunctionDeclaration> functions,
        bool allowVoidResult)
    {
        if (call.Name == Builtins.EntryPointName)
        {
            throw new ParserException($"The entry-point function '{Builtins.EntryPointName}' cannot be called.");
        }

        if (Builtins.Arities.TryGetValue(call.Name, out int builtinArity))
        {
            bool hasInvalidArity = builtinArity >= 0
                ? call.Arguments.Count != builtinArity
                : call.Arguments.Count == 0;
            if (hasInvalidArity)
            {
                throw new ParserException($"Function '{call.Name}' has invalid number of arguments.");
            }
        }
        else if (functions.TryGetValue(call.Name, out FunctionDeclaration? function) && function is not null)
        {
            if (function.Parameters.Count != call.Arguments.Count)
            {
                throw new ParserException(
                    $"Function '{call.Name}' expects {function.Parameters.Count} argument(s).");
            }

            if (function.ReturnType == FunctionReturnType.Void && !allowVoidResult)
            {
                throw new ParserException(
                    $"Void function '{call.Name}' can only be called as a standalone expression statement.");
            }
        }
        else
        {
            throw new ParserException($"Unknown function '{call.Name}'.");
        }

        foreach (Expression argument in call.Arguments)
        {
            ValidateExpression(argument, variables, functions);
        }
    }

    /// <summary>
    /// Проверяет, является ли текущая лексема идентификатором с указанным именем.
    /// </summary>
    private static void EnsureVariableNameIsAllowed(string name)
    {
        if (name == Builtins.Print)
        {
            throw new ParserException($"The name '{Builtins.Print}' is reserved for the output statement.");
        }
    }

    private bool IsIdentifier(string name)
    {
        return _current.Type == TokenType.Identifier && _current.Value?.ToString() == name;
    }

    /// <summary>
    /// Возвращает лексему со смещением от текущей позиции, не меняя позицию парсера.
    /// Если запрошенная позиция выходит за список, возвращает последнюю лексему.
    /// </summary>
    private Token Peek(int offset)
    {
        return _index + offset < _tokens.Count ? _tokens[_index + offset] : _tokens[^1];
    }

    /// <summary>
    /// Проверяет тип текущей лексемы, возвращает её и переходит к следующей.
    /// При несовпадении ожидаемого и фактического типов выбрасывает ParserException.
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
    /// Перемещает текущую позицию на следующую лексему, не выходя за конец списка.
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