# Sistema de Gestão de Biblioteca Universitária - TP2

Modelagem (UML) e implementação orientada a objetos em C# (.NET 10).

## Estrutura
- `docs/` - relatório em PDF (`TP2-Relatorio.pdf`), fontes dos diagramas (`docs/uml`: Mermaid `.mmd` e Graphviz `.dot`) e imagens (`docs/img`).
- `src/` - código-fonte (`Dominio`, `Servicos`, `Excecoes`, `Interface`).
- `tools/` - scripts: verificação de rastreabilidade modelo-código e geração do PDF.

## Como executar
```
cd src
dotnet run              # menu interativo
dotnet run -- --demo    # roteiro automático dos 3 cenários
```

## Diagramas
Os arquivos `.mmd` renderizam direto no GitHub (cole em um bloco ```mermaid). Os `.dot` abrem com Graphviz.
