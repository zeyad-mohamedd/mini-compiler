import re
import sys
from collections import deque

TOKEN_PATTERN = r'\b(?:int|float|string)\b|[a-zA-Z_][a-zA-Z0-9_]*|\d+\.\d+|\d+|"[^"]*"|[=+\-*/();]'
TYPES = ("int", "float", "string")
PRECEDENCE = {"+": 1, "-": 1, "*": 2, "/": 2}
OPCODES = {"+": "ADD", "-": "SUB", "*": "MUL", "/": "DIV"}


class CompileError(Exception):
    pass


def tokenize(code):
    tokens = re.findall(TOKEN_PATTERN, code)
    return deque(tokens)


def to_postfix(expr_tokens):
    output, stack = [], []
    for tok in expr_tokens:
        if tok in PRECEDENCE:
            while stack and stack[-1] != "(" and PRECEDENCE[stack[-1]] >= PRECEDENCE[tok]:
                output.append(stack.pop())
            stack.append(tok)
        elif tok == "(":
            stack.append(tok)
        elif tok == ")":
            while stack and stack[-1] != "(":
                output.append(stack.pop())
            if not stack:
                raise CompileError("Syntax error: unbalanced parentheses")
            stack.pop()
        else:
            output.append(tok)
    while stack:
        top = stack.pop()
        if top == "(":
            raise CompileError("Syntax error: unbalanced parentheses")
        output.append(top)
    return output


def parse(tokens, symbols):
    tokens = deque(tokens)
    if not tokens or tokens[0] not in TYPES:
        raise CompileError("Syntax error: statement must start with int, float or string")
    var_type = tokens.popleft()
    if not tokens or not re.fullmatch(r"[a-zA-Z_]\w*", tokens[0]):
        raise CompileError("Syntax error: expected a variable name")
    name = tokens.popleft()
    if name in symbols:
        raise CompileError(f"Semantic error: '{name}' is already declared")
    if not tokens or tokens.popleft() != "=":
        raise CompileError("Syntax error: expected '='")
    expr = list(tokens)
    if expr and expr[-1] == ";":
        expr.pop()
    if not expr:
        raise CompileError("Syntax error: missing expression")
    return var_type, name, expr


def infer_type(expr, symbols):
    kinds = set()
    for tok in expr:
        if tok in PRECEDENCE or tok in "()":
            continue
        if tok.startswith('"'):
            kinds.add("string")
        elif re.fullmatch(r"\d+", tok):
            kinds.add("int")
        elif re.fullmatch(r"\d+\.\d+", tok):
            kinds.add("float")
        elif tok in symbols:
            kinds.add(symbols[tok])
        else:
            raise CompileError(f"Semantic error: undeclared variable '{tok}'")
    if "string" in kinds and kinds != {"string"}:
        raise CompileError("Semantic error: cannot mix string and numeric values")
    if kinds == {"string"}:
        return "string"
    return "float" if "float" in kinds else "int"


def check_types(var_type, name, expr, symbols):
    found = infer_type(expr, symbols)
    if found == var_type or (var_type == "float" and found == "int"):
        return
    raise CompileError(f"Semantic error: cannot assign {found} to {var_type} variable '{name}'")


def three_address(postfix):
    stack, code, n = [], [], 0
    for tok in postfix:
        if tok in PRECEDENCE:
            if len(stack) < 2:
                raise CompileError("Syntax error: malformed expression")
            right, left = stack.pop(), stack.pop()
            n += 1
            temp = f"t{n}"
            code.append(f"{temp} = {left} {tok} {right}")
            stack.append(temp)
        else:
            stack.append(tok)
    if len(stack) != 1:
        raise CompileError("Syntax error: malformed expression")
    return code, stack[0]


def fold(postfix, symbols, values):
    stack = []
    for tok in postfix:
        if tok in PRECEDENCE:
            right, left = stack.pop(), stack.pop()
            if isinstance(left, (int, float)) and isinstance(right, (int, float)):
                if tok == "/" and right == 0:
                    raise CompileError("Semantic error: division by zero")
                stack.append(apply(tok, left, right))
            else:
                stack.append(("op", tok, left, right))
        elif re.fullmatch(r"\d+", tok):
            stack.append(int(tok))
        elif re.fullmatch(r"\d+\.\d+", tok):
            stack.append(float(tok))
        elif tok.startswith('"'):
            stack.append(tok)
        else:
            stack.append(values[tok] if tok in values else tok)
    return stack[0]


def apply(op, a, b):
    if op == "+":
        return a + b
    if op == "-":
        return a - b
    if op == "*":
        return a * b
    if b == 0:
        raise CompileError("Semantic error: division by zero")
    return a / b


def render(node):
    if isinstance(node, tuple):
        return f"({render(node[2])} {node[1]} {render(node[3])})"
    return str(node)


def assembly(postfix, name):
    stack, lines, reg = [], [], 0
    for tok in postfix:
        if tok in PRECEDENCE:
            right, left = stack.pop(), stack.pop()
            reg += 1
            dest = f"R{reg}"
            lines.append(f"LOAD  {dest}, {left}")
            lines.append(f"{OPCODES[tok]:<5} {dest}, {dest}, {right}")
            stack.append(dest)
        else:
            stack.append(tok)
    lines.append(f"STORE {name}, {stack[0]}")
    return lines


def compile_statement(source, symbols, values):
    tokens = tokenize(source)
    token_list = list(tokens)
    var_type, name, expr = parse(token_list, symbols)
    check_types(var_type, name, expr, symbols)
    postfix = to_postfix(expr)
    tac, result = three_address(postfix)
    folded = fold(postfix, symbols, values)
    symbols[name] = var_type
    if isinstance(folded, (int, float)):
        values[name] = int(folded) if var_type == "int" else float(folded)
    elif isinstance(folded, str):
        values[name] = folded
    return {
        "tokens": token_list,
        "postfix": postfix,
        "tac": tac + [f"{name} = {result}"],
        "optimized": f"{name} = {render(folded)}",
        "assembly": assembly(postfix, name),
        "type": var_type,
    }


def show(source, symbols, values):
    print(f"source: {source}")
    try:
        out = compile_statement(source, symbols, values)
    except CompileError as err:
        print(f"  {err}\n")
        return
    print(f"  tokens:    {out['tokens']}")
    print(f"  postfix:   {out['postfix']}")
    print("  intermediate code:")
    for line in out["tac"]:
        print(f"    {line}")
    print(f"  optimized: {out['optimized']}")
    print("  assembly:")
    for line in out["assembly"]:
        print(f"    {line}")
    print(f"  symbol table: {symbols}\n")


DEMO = [
    "int a = 5 + 5 * 10;",
    "int b = a * (2 + 3);",
    "float c = 7 / 2;",
    "int d = 10 / 0;",
    'string s = "hello";',
    "int e = s + 1;",
    "int a = 1;",
    "int f = g + 1;",
]


def main():
    symbols, values = {}, {}
    if len(sys.argv) > 1 and sys.argv[1] == "--demo":
        for line in DEMO:
            show(line, symbols, values)
        return
    print("Enter a declaration such as: int x = 5 + 80;   (empty line to quit)")
    while True:
        try:
            line = input("> ").strip()
        except EOFError:
            break
        if not line:
            break
        show(line, symbols, values)


if __name__ == "__main__":
    main()
