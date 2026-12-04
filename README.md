# 🛠️ Mini Compiler

A small compiler that walks a one-line variable declaration through the classic compiler phases. Written for a university compiler course. It exists in two versions: a C# console version and a Python notebook version that goes further, up to code generation.

Example input: `int a = 5 + 5`

## 🔄 Phases

1. **Lexical analysis**: a regex-based tokenizer for keywords, identifiers, numbers, strings and operators.
2. **Syntax analysis**: checks the token order and builds the parse tree.
3. **Semantic analysis**: symbol table, undeclared variable check, type checking.
4. **Intermediate code, optimization and code generation** (Python notebook): three-address style code, constant folding, then Python and assembly-style output.

## 📁 Contents

| Path | Description |
|------|-------------|
| `csharp/Program.cs` | Extended C# compiler. Statements with `+ - * /` and parentheses, `int`, `float` and `string` types, variables used inside expressions, redeclaration and undeclared variable errors, type mismatch and division by zero errors, an interactive prompt and a built-in demo. |
| `csharp/original/CompilerAnalysis.csx` | The original course version (declaration with `+` only). |
| `python/compiler.py` | Runnable command-line version of the full pipeline. Precedence-aware expression parsing (shunting-yard), parentheses, `int`, `float` and `string`, type and undeclared variable checks, redeclaration and division by zero errors, three-address code, constant folding and register-style assembly output. Run it with `--demo` or type statements interactively. |
| `python/compiler_full.ipynb` | The full notebook: all phases, parse tree drawing, optimization, Python and assembly output. |
| `python/compiler_basic.ipynb` | The earlier, smaller notebook (lexer, parser, semantic check, intermediate code). |
| `docs/` | Parse tree images, a Graphviz `.dot` file for `x = 5 + 3 * 2`, and the output of the original C# version. |

## ▶️ Run

C# (.NET): create a console project, replace `Program.cs` with `csharp/Program.cs`, then `dotnet run`. Type a statement such as `int x = 5 + 80;`, or press Enter on an empty line to run the demo.

Python script: `python3 python/compiler.py --demo` runs a built-in demo, `python3 python/compiler.py` takes statements such as `int x = 5 + 80;` interactively. No packages needed.

Python notebook: open `python/compiler_full.ipynb` in Jupyter or Google Colab and run all cells. The parse tree cell needs `anytree`, `matplotlib` and `networkx`.

## 🎬 Python compiler demo

![Compiler demo](docs/compiler_demo.gif)

![Compiler output](docs/compiler_run.png)

Captured from a real run of `python/compiler.py --demo`. The console text was rendered into the images above.

## 🌳 Parse tree

![Parse tree](docs/parse_tree_enhanced.png)

## 🖨️ Output of the original C# version

![Output](docs/csharp_output.png)
