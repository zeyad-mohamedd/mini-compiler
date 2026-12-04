using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

enum TokenType { Keyword, Identifier, Number, StringLiteral, Operator, Semicolon }

class Token
{
    public TokenType Type;
    public string Text;
    public Token(TokenType type, string text)
    {
        Type = type;
        Text = text;
    }
}

class CompileError : Exception
{
    public string Phase;
    public CompileError(string phase, string message) : base(message)
    {
        Phase = phase;
    }
}

class Value
{
    public string Type;
    public double Num;
    public string Str;

    public override string ToString()
    {
        if (Type == "string") return "\"" + Str + "\"";
        if (Type == "int") return ((long)Num).ToString(CultureInfo.InvariantCulture);
        return Num.ToString(CultureInfo.InvariantCulture);
    }
}

class SymbolInfo
{
    public string Type;
    public Value Value;
}

static class Lexer
{
    static readonly Regex TokenRegex = new Regex(
        @"\s*(?:(?<kw>\b(?:int|float|string|if|else)\b)|(?<id>[A-Za-z_][A-Za-z0-9_]*)|(?<num>\d+(?:\.\d+)?)|(?<str>""[^""]*"")|(?<op>[=+\-*/()])|(?<semi>;)|(?<bad>\S))");

    public static List<Token> Tokenize(string code)
    {
        var tokens = new List<Token>();
        foreach (Match m in TokenRegex.Matches(code))
        {
            Token token;
            if (m.Groups["kw"].Success) token = new Token(TokenType.Keyword, m.Groups["kw"].Value);
            else if (m.Groups["id"].Success) token = new Token(TokenType.Identifier, m.Groups["id"].Value);
            else if (m.Groups["num"].Success) token = new Token(TokenType.Number, m.Groups["num"].Value);
            else if (m.Groups["str"].Success) token = new Token(TokenType.StringLiteral, m.Groups["str"].Value.Trim('"'));
            else if (m.Groups["op"].Success) token = new Token(TokenType.Operator, m.Groups["op"].Value);
            else if (m.Groups["semi"].Success) token = new Token(TokenType.Semicolon, ";");
            else throw new CompileError("Lexical", "Unknown character '" + m.Groups["bad"].Value + "'");

            Console.WriteLine("Token: " + token.Type + " -> " + token.Text);
            tokens.Add(token);
        }
        return tokens;
    }
}

class Parser
{
    readonly List<Token> tokens;
    readonly Dictionary<string, SymbolInfo> symbols;
    int pos;

    public Parser(List<Token> tokens, Dictionary<string, SymbolInfo> symbols)
    {
        this.tokens = tokens;
        this.symbols = symbols;
    }

    Token Peek()
    {
        return pos < tokens.Count ? tokens[pos] : null;
    }

    Token Next()
    {
        return tokens[pos++];
    }

    bool IsOperator(string op)
    {
        Token t = Peek();
        return t != null && t.Type == TokenType.Operator && t.Text == op;
    }

    public void ParseStatement()
    {
        if (tokens.Count == 0) throw new CompileError("Syntax", "Empty input");

        string declaredType = null;
        Token first = Peek();
        if (first.Type == TokenType.Keyword)
        {
            if (first.Text == "if" || first.Text == "else")
                throw new CompileError("Syntax", "Control statements are not supported yet");
            declaredType = Next().Text;
        }

        Token name = Peek();
        if (name == null || name.Type != TokenType.Identifier)
            throw new CompileError("Syntax", "Expected variable name");
        Next();
        Console.WriteLine("Parsed Variable: " + name.Text);

        if (!IsOperator("="))
            throw new CompileError("Syntax", "Expected '=' after variable name");
        Next();
        Console.WriteLine("Parsed Operator: =");

        Value value = ParseExpression();

        if (Peek() != null && Peek().Type == TokenType.Semicolon) Next();
        if (Peek() != null)
            throw new CompileError("Syntax", "Unexpected token '" + Peek().Text + "'");

        Analyze(declaredType, name.Text, value);
    }

    void Analyze(string declaredType, string name, Value value)
    {
        if (declaredType != null)
        {
            if (symbols.ContainsKey(name))
                throw new CompileError("Semantic", "Variable '" + name + "' is already declared");
        }
        else
        {
            if (!symbols.ContainsKey(name))
                throw new CompileError("Semantic", "Undeclared Variable '" + name + "'");
            declaredType = symbols[name].Type;
        }

        bool ok = declaredType == value.Type || (declaredType == "float" && value.Type == "int");
        if (!ok)
            throw new CompileError("Semantic", "Type Mismatch: cannot assign " + value.Type + " to " + declaredType);

        Console.WriteLine("Type Check Passed");
        if (declaredType == "float" && value.Type == "int")
            value = new Value { Type = "float", Num = value.Num };
        symbols[name] = new SymbolInfo { Type = declaredType, Value = value };
        Console.WriteLine("Symbol Table: " + name + " -> " + declaredType + " = " + value);
    }

    Value ParseExpression()
    {
        Value left = ParseTerm();
        while (IsOperator("+") || IsOperator("-"))
        {
            string op = Next().Text;
            Console.WriteLine("Parsed Operator: " + op);
            Value right = ParseTerm();
            left = Apply(op, left, right);
        }
        return left;
    }

    Value ParseTerm()
    {
        Value left = ParseFactor();
        while (IsOperator("*") || IsOperator("/"))
        {
            string op = Next().Text;
            Console.WriteLine("Parsed Operator: " + op);
            Value right = ParseFactor();
            left = Apply(op, left, right);
        }
        return left;
    }

    Value ParseFactor()
    {
        Token t = Peek();
        if (t == null) throw new CompileError("Syntax", "Expected a value");

        if (t.Type == TokenType.Number)
        {
            Next();
            Console.WriteLine("Parsed number: " + t.Text);
            bool isInt = !t.Text.Contains(".");
            return new Value
            {
                Type = isInt ? "int" : "float",
                Num = double.Parse(t.Text, CultureInfo.InvariantCulture)
            };
        }

        if (t.Type == TokenType.StringLiteral)
        {
            Next();
            Console.WriteLine("Parsed string: " + t.Text);
            return new Value { Type = "string", Str = t.Text };
        }

        if (t.Type == TokenType.Identifier)
        {
            Next();
            if (!symbols.ContainsKey(t.Text))
                throw new CompileError("Semantic", "Undeclared Variable '" + t.Text + "'");
            Console.WriteLine("Parsed variable: " + t.Text);
            return symbols[t.Text].Value;
        }

        if (IsOperator("("))
        {
            Next();
            Value inner = ParseExpression();
            if (!IsOperator(")")) throw new CompileError("Syntax", "Expected ')'");
            Next();
            return inner;
        }

        throw new CompileError("Syntax", "Unexpected token '" + t.Text + "'");
    }

    static Value Apply(string op, Value a, Value b)
    {
        if (a.Type == "string" || b.Type == "string")
        {
            if (op == "+" && a.Type == "string" && b.Type == "string")
                return new Value { Type = "string", Str = a.Str + b.Str };
            throw new CompileError("Semantic", "Operator '" + op + "' cannot be applied to " + a.Type + " and " + b.Type);
        }

        bool bothInt = a.Type == "int" && b.Type == "int";
        double result;
        switch (op)
        {
            case "+": result = a.Num + b.Num; break;
            case "-": result = a.Num - b.Num; break;
            case "*": result = a.Num * b.Num; break;
            default:
                if (b.Num == 0) throw new CompileError("Semantic", "Division by zero");
                result = bothInt ? Math.Truncate(a.Num / b.Num) : a.Num / b.Num;
                break;
        }
        return new Value { Type = bothInt ? "int" : "float", Num = result };
    }
}

class Compiler
{
    static readonly Dictionary<string, SymbolInfo> symbolTable = new Dictionary<string, SymbolInfo>();

    static readonly string[] Demo =
    {
        "int x = 5 + 80;",
        "float y = x * 2.5;",
        "string s = \"hello\" + \" world\";",
        "int z = (x - 5) / 4;",
        "int bad = x + missing;",
        "int count = \"text\";",
        "int q = 10 / 0;",
        "int broken = ;"
    };

    static void Compile(string line)
    {
        Console.WriteLine();
        Console.WriteLine("Source: " + line);
        try
        {
            Console.WriteLine("--- Lexical analysis ---");
            List<Token> tokens = Lexer.Tokenize(line);
            Console.WriteLine("--- Syntax and semantic analysis ---");
            new Parser(tokens, symbolTable).ParseStatement();
        }
        catch (CompileError e)
        {
            Console.WriteLine(e.Phase + " Error: " + e.Message);
        }
    }

    static void Main()
    {
        Console.WriteLine("Mini compiler. Type a statement such as: int x = 5 + 80;");
        Console.WriteLine("Press Enter on an empty line to run the demo, type exit to quit.");

        while (true)
        {
            Console.Write("> ");
            string line = Console.ReadLine();
            if (line == null || line.Trim() == "exit") break;

            if (line.Trim() == "")
            {
                foreach (string sample in Demo) Compile(sample);
                continue;
            }
            Compile(line);
        }
    }
}
