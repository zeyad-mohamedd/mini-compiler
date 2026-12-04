# 🛠️ Mini Compiler

A small compiler that takes a statement such as `int a = 5 + 5` through the classic compiler phases: tokenizing, parsing, semantic checks, intermediate code, optimization and code generation. Written for a university compiler course.

The strongest version is the Python one (`python/compiler.py`). A C# console version is included as well.

## 🎬 Python compiler demo

![Compiler demo](docs/compiler_demo.gif)

![Compiler output](docs/compiler_run.png)

Captured from a real run of `python/compiler.py --demo`. The console text was rendered into the images above.

## ✨ Features

- Precedence-aware expression parsing (shunting-yard) with parentheses and `+ - * /`.
- `int`, `float` and `string` types with type checking.
- Symbol table, redeclaration and undeclared variable errors, division by zero errors.
- Three-address intermediate code, constant folding and register-style assembly output.
- Interactive prompt and a built-in demo.

## 🔄 Phases

1. **Lexical analysis**: a regex-based tokenizer for keywords, identifiers, numbers, strings and operators.
2. **Syntax analysis**: checks the token order and builds the parse tree.
3. **Semantic analysis**: symbol table, undeclared variable check, type checking.
4. **Intermediate code, optimization and code generation**: three-address style code, constant folding, then Python and assembly-style output.

## ▶️ Run

Python script: `python3 python/compiler.py --demo` runs a built-in demo, `python3 python/compiler.py` takes statements such as `int x = 5 + 80;` interactively. No packages needed.

Python notebook: open `python/compiler_full.ipynb` in Jupyter or Google Colab and run all cells. The parse tree cell needs `anytree`, `matplotlib` and `networkx`.

C# (.NET): create a console project, replace `Program.cs` with `csharp/Program.cs`, then `dotnet run`. Type a statement such as `int x = 5 + 80;`, or press Enter on an empty line to run the demo.

## 🌳 Parse tree

![Parse tree](docs/parse_tree_enhanced.png)

## 📁 Contents

| Path | Description |
|------|-------------|
| `python/compiler.py` | Runnable command-line version of the full pipeline. |
| `python/compiler_full.ipynb` | The full notebook: all phases, parse tree drawing, optimization, Python and assembly output. |
| `python/compiler_basic.ipynb` | The earlier, smaller notebook (lexer, parser, semantic check, intermediate code). |
| `csharp/Program.cs` | Extended C# compiler. Statements with `+ - * /` and parentheses, `int`, `float` and `string` types, variables used inside expressions, error reporting, an interactive prompt and a built-in demo. |
| `csharp/original/CompilerAnalysis.csx` | The original course version (declaration with `+` only). |
| `docs/` | Parse tree images, a Graphviz `.dot` file for `x = 5 + 3 * 2`, and the output of the original C# version. |

## 🖨️ Output of the original C# version

![Output](docs/csharp_output.png)
