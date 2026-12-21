"""Compara membros do diagrama de classes (Mermaid) com o codigo C#. Uso: python3 verificar_rastreabilidade.py"""
import re, pathlib, sys
raiz = pathlib.Path(__file__).resolve().parent.parent
mmd = (raiz/"docs/uml/01-diagrama-classes.mmd").read_text(encoding="utf-8")

# --- modelo ---
modelo = {}
for m in re.finditer(r"^class (\w+)(?: \{(.*?)^\})?", mmd, re.S|re.M):
    nome, corpo = m.group(1), m.group(2) or ""
    membros = set()
    for linha in corpo.splitlines():
        linha = linha.strip()
        if not linha or linha.startswith("<<"): continue
        if linha[0] in "+-#~": linha = linha[1:]
        mm = re.match(r"(\w+)", linha)
        if mm and nome not in ("TipoMembro","EstadoConservacao") : membros.add(mm.group(1))
    modelo[nome] = membros
enums = {"TipoMembro":{"Aluno","Professor","Funcionario"},"EstadoConservacao":{"Novo","Bom","Regular","Danificado"}}

# --- codigo ---
codigo, arquivo = {}, {}
for f in sorted((raiz/"src").rglob("*.cs")):
    txt = f.read_text(encoding="utf-8")
    partes = re.split(r"^(?:public |internal )?(?:static |abstract )?(?:class|enum) (\w+)", txt, flags=re.M)
    for i in range(1, len(partes), 2):
        nome, corpo = partes[i], partes[i+1]
        arquivo[nome] = str(f.relative_to(raiz))
        ms = set()
        if "enum" in txt.split(nome)[0][-12:]:
            ms = set(re.findall(r"\b([A-Z]\w+)\b", corpo.split("}")[0]))
        for mm in re.finditer(r"^\s+(?:public|private|internal|protected)\s+(?:static |abstract |virtual |override |readonly |const )*[\w<>\[\],\? ]*?\s*(\w+)\s*(?:\(|\{|=|;)", corpo, re.M):
            ms.add(mm.group(1))
        codigo[nome] = ms

print("== Classes do modelo sem classe no codigo ==")
for c in modelo:
    if c not in codigo: print("  ", c)
print("== Classes do codigo fora do modelo ==")
for c in codigo:
    if c not in modelo and c not in {"BibliotecaException","DadoInvalidoException","EntidadeNaoEncontradaException","CadastroDuplicadoException","ExemplarIndisponivelException","LimiteEmprestimosExcedidoException","ReservaNaoPermitidaException"}:
        print("  ", c, "->", arquivo[c])
print("== Membros divergentes (por classe) ==")
for c, ms in modelo.items():
    if c in codigo and c not in enums:
        faltam = ms - codigo[c]; extras = codigo[c] - ms
        if faltam: print(f"  {c}: no modelo e nao no codigo: {sorted(faltam)}")
        if extras: print(f"  {c}: no codigo e nao no modelo: {sorted(extras)}")
