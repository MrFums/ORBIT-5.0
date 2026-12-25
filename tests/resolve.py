"""Write the source as one SPT version compiles it: python tests/resolve.py 4.1 <empty folder>

The harnesses link single source files and some cut methods out of them as text, so they need plain files without the other
version's #if parts. X.Spt41.cs lands as X.cs. For 5.0 the files in tests-spt5 go over the ones in tests. run-port-checks.py calls this.
"""
import re
import shutil
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
SKIP = {"bin", "obj", "dist", "node_modules"}
NAMES = {"SPT5", "SPT41", "BOT_FIXES"}


def resolve(text, on):
    out, stack = [], []  # True/False: one of ours, None: a #if that's kept
    for line in text.split("\n"):
        m = re.match(r"\s*#(if|elif|else|endif)\b\s*(.*)", line)
        if m:
            kind, expr = m[1], m[2].split("//")[0]
            if kind == "if" and set(re.findall(r"\w+", expr)) <= NAMES:
                expr = re.sub(r"\w+", lambda t: str(t[0] in on), expr)
                stack.append(eval(expr.replace("&&", " and ").replace("||", " or ").replace("!", " not ").strip()))
                continue
            if kind != "if" and stack and stack[-1] is not None:
                if kind == "elif":
                    sys.exit("#elif isn't handled here: use #else")
                if kind == "else":
                    stack[-1] = not stack[-1]
                else:
                    stack.pop()
                continue
            if all(x is not False for x in stack):
                out.append(line)
            if kind == "if":
                stack.append(None)
            elif kind == "endif" and stack:
                stack.pop()
            continue
        if all(x is not False for x in stack):
            out.append(line)
    return "\n".join(out)


def write(spt, out):
    five = spt == "5.0"
    on = {"SPT5", "BOT_FIXES"} if five else {"SPT41"}
    mine, other = (".Spt5.", ".Spt41.") if five else (".Spt41.", ".Spt5.")
    files = [p for p in ROOT.rglob("*") if p.is_file()
             and not any(x in SKIP or x.startswith(".") for x in p.relative_to(ROOT).parts)]
    # the plain names first, then this version's own files, then the 5.0 harness files
    files.sort(key=lambda p: (mine in p.name, p.relative_to(ROOT).parts[0] == "tests-spt5"))
    for p in files:
        rel = p.relative_to(ROOT)
        if other in p.name:
            continue
        if rel.parts[0] == "tests-spt5":
            if not five:
                continue
            rel = Path("tests", *rel.parts[1:])
        to = Path(out) / rel.with_name(p.name.replace(mine, "."))
        to.parent.mkdir(parents=True, exist_ok=True)
        if p.suffix == ".cs":
            text = p.read_text(encoding="utf-8-sig").replace("\r\n", "\n")
            to.write_text(resolve(text, on), encoding="utf-8", newline="\n")
        else:
            shutil.copyfile(p, to)


if __name__ == "__main__":
    write(sys.argv[1], sys.argv[2])
