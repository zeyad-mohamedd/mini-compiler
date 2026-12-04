using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

class Compiler
{
    static Dictionary<string, string> symbolTable = new Dictionary<string, string>();

    static void Main()
    {
        string code = "int x = 5 + 80";
        Queue<string> tokens = LexicalAnalysis(code);

        var syntaxResult = SyntaxAnalysis(tokens);
        if (syntaxResult.isValid)
        {
            SemanticAnalysis(syntaxResult.variable, syntaxResult.value);
        }

        Console.ReadKey();
    }

    // Lexical Analysis
    static Queue<string> LexicalAnalysis(string code)
    {
        string pattern = @"\b(int|float|string|if|else)\b|[a-zA-Z_][a-zA-Z0-9_]*|\d+|[=+;]";
        MatchCollection matches = Regex.Matches(code, pattern);
        Queue<string> tokens = new Queue<string>();

        foreach (Match match in matches)
        {
            Console.WriteLine("Token: " + match.Value);
            tokens.Enqueue(match.Value);
        }
        return tokens;
    }

    // Syntax Analysis
    static (bool isValid, string variable, string value) SyntaxAnalysis(Queue<string> tokens)
    {
        if (tokens.Count == 0)
        {
            Console.WriteLine("Syntax Error: Empty input");
            return (false, "", "");
        }

        string variable = "";
        string value = "";
        string token = tokens.Dequeue();

        if (token == "int" || token == "float" || token == "string")
        {
            string varType = token;
            if (tokens.Count == 0)
            {
                Console.WriteLine("Syntax Error: Expected variable name");
                return (false, "", "");
            }
            token = tokens.Dequeue();

            if (Regex.IsMatch(token, "^[a-zA-Z_][a-zA-Z0-9_]*$"))
            {
                Console.WriteLine("Parsed Variable: " + token);
                variable = token;

                // SymbolTable
                if (!symbolTable.ContainsKey(variable))
                {
                    symbolTable[variable] = varType;
                    Console.WriteLine($"Added to Symbol Table: {variable} -> {varType}");
                }

                if (tokens.Count > 0)
                {
                    string op = tokens.Dequeue();
                    if (op == "=")
                    {
                        Console.WriteLine("Parsed Operator: " + op);
                        value = ParseExpression(tokens);
                        if (value != null)
                            return (true, variable, value);
                    }
                }
            }
        }
        Console.WriteLine("Syntax Error!");
        return (false, "", "");
    }

    static string ParseExpression(Queue<string> tokens)
    {
        if (tokens.Count == 0)
        {
            Console.WriteLine("Syntax Error: Expected value after operator");
            return null;
        }

        string token = tokens.Dequeue();
        if (int.TryParse(token, out _) || Regex.IsMatch(token, "^[a-zA-Z_][a-zA-Z0-9_]*$"))
        {
            Console.WriteLine("Parsed number or variable: " + token);
            string result = token;
            if (tokens.Count > 0)
            {
                string op = tokens.Dequeue();
                if (op == "+")
                {
                    Console.WriteLine("Parsed Operator: " + op);
                    string nextValue = ParseExpression(tokens);
                    if (nextValue != null)
                        result += " + " + nextValue;
                }
            }
            return result;
        }
        Console.WriteLine("Syntax Error!");
        return null;
    }

    // Semantic Analysis
    static void SemanticAnalysis(string variable, string value)
    {
        if (symbolTable.ContainsKey(variable))
        {
            string expectedType = symbolTable[variable];

            int evaluatedValue = 0;
            try
            {
                string[] parts = value.Split('+');
                foreach (string part in parts)
                {
                    evaluatedValue += int.Parse(part.Trim());
                }
            }
            catch
            {
                Console.WriteLine("Error: Invalid expression");
            }

            if ((expectedType == "int" && int.TryParse(evaluatedValue.ToString(), out _)) ||
                (expectedType == "string" && !int.TryParse(evaluatedValue.ToString(), out _)))
            {
                Console.WriteLine("Type Check Passed");
            }
            else
            {
                Console.WriteLine("Type Mismatch Error!");
            }
        }
        else
        {
            Console.WriteLine("Semantic Error: Undeclared Variable");
        }
    }
}
