"""Gera o PDF de entrega do TP2. Uso: python3 tools/gerar_pdf.py "Seu Nome" "CODIGO-DISCIPLINA" """
import sys, pathlib
from PIL import Image as PILImage
from reportlab.lib.pagesizes import A4
from reportlab.lib.units import cm
from reportlab.lib import colors
from reportlab.lib.styles import getSampleStyleSheet, ParagraphStyle
from reportlab.platypus import (SimpleDocTemplate, Paragraph, Spacer, Image, PageBreak,
                                Table, TableStyle, KeepTogether)

NOME = sys.argv[1] if len(sys.argv) > 1 else "[SEU NOME]"
DISC = sys.argv[2] if len(sys.argv) > 2 else "[CODIGO DA DISCIPLINA]"
raiz = pathlib.Path(__file__).resolve().parent.parent
img = raiz / "docs" / "img"
saida = raiz / "docs" / "TP2-Relatorio.pdf"

ss = getSampleStyleSheet()
H1 = ParagraphStyle("H1", parent=ss["Heading1"], fontSize=16, spaceBefore=6, spaceAfter=8)
H2 = ParagraphStyle("H2", parent=ss["Heading2"], fontSize=12.5, spaceBefore=8, spaceAfter=4)
P = ParagraphStyle("P", parent=ss["BodyText"], fontSize=10, leading=14, spaceAfter=5)
S = ParagraphStyle("S", parent=P, fontSize=8.5, leading=11, spaceAfter=0)
SB = ParagraphStyle("SB", parent=S, fontName="Helvetica-Bold")
CAP = ParagraphStyle("CAP", parent=P, fontSize=8.5, textColor=colors.HexColor("#555555"), alignment=1)


def figura(nome, largura=17.2 * cm, altura=23 * cm, legenda=None):
    w, h = PILImage.open(img / nome).size
    esc = min(largura / w, altura / h)
    itens = [Image(str(img / nome), width=w * esc, height=h * esc)]
    if legenda:
        itens.append(Paragraph(legenda, CAP))
    return KeepTogether(itens)


def tabela(linhas, larguras, cab=True):
    dados = [[Paragraph(str(c), SB if (cab and i == 0) else S) for c in l] for i, l in enumerate(linhas)]
    t = Table(dados, colWidths=larguras, repeatRows=1 if cab else 0)
    est = [("GRID", (0, 0), (-1, -1), 0.4, colors.HexColor("#999999")),
           ("VALIGN", (0, 0), (-1, -1), "TOP"),
           ("TOPPADDING", (0, 0), (-1, -1), 3), ("BOTTOMPADDING", (0, 0), (-1, -1), 3)]
    if cab:
        est.append(("BACKGROUND", (0, 0), (-1, 0), colors.HexColor("#E8EDF5")))
    t.setStyle(TableStyle(est))
    return t


def rodape(c, d):
    c.saveState()
    c.setFont("Helvetica", 8)
    c.setFillColor(colors.HexColor("#666666"))
    c.drawString(1.8 * cm, 1.0 * cm, f"{NOME} - {DISC} - TP2")
    c.drawRightString(A4[0] - 1.8 * cm, 1.0 * cm, f"Página {d.page}")
    c.restoreState()


e = []
# ---------------- Capa ----------------
e += [Spacer(1, 3 * cm),
      Paragraph("TP2 - Modelagem e Implementação Orientada a Objetos", ParagraphStyle("T", parent=H1, fontSize=22, leading=28)),
      Paragraph("Sistema de Gestão de Biblioteca Universitária", ParagraphStyle("T2", parent=H1, fontSize=15)),
      Spacer(1, 1 * cm),
      Paragraph(f"<b>Aluno:</b> {NOME}", P),
      Paragraph(f"<b>Disciplina:</b> {DISC}", P),
      Paragraph("<b>Linguagem / plataforma:</b> C# (.NET 10)", P),
      Spacer(1, 1 * cm),
      Paragraph("<b>Conteúdo deste PDF</b>", P),
      Paragraph("1. Premissas e visão geral<br/>2. Diagrama de classes<br/>3. Rastreabilidade casos de uso para classes<br/>"
                "4. Diagramas de sequência (3 cenários)<br/>5. Diagramas de comunicação (3 cenários)<br/>"
                "6. Decisões de implementação<br/>7. Relatório de rastreabilidade modelo-código", P),
      PageBreak()]

# ---------------- 1. Premissas ----------------
e += [Paragraph("1. Premissas e visão geral", H1),
      Paragraph("O sistema gerencia o acervo (livros e exemplares físicos), os membros (aluno, professor, funcionário) e o ciclo de "
                "empréstimo, devolução, reserva e multa por atraso. Os atores são o <b>Membro</b> (consulta, solicita empréstimo, "
                "devolução e reserva) e o <b>Bibliotecário</b> (cadastra acervo e membros, processa empréstimos e devoluções, aplica multas).", P),
      Paragraph("Regras de negócio de referência implementadas: prazo padrão de 14 dias; multa por dia corrido de atraso; no máximo 3 "
                "empréstimos ativos simultâneos por membro; reserva somente quando o livro já está emprestado.", P),
      Paragraph("Premissas assumidas (a especificação não define):", H2),
      tabela([["Id", "Premissa", "Motivo"],
              ["P1", "Valor da multa: R$ 1,00 por dia corrido de atraso (constante <i>RegrasBiblioteca.MultaPorDia</i>).",
               "A especificação fixa a forma de cobrança, não o valor. Basta alterar a constante."],
              ["P2", "A reserva é feita sobre o <b>Livro</b> (entidade Reserva = livro + membro + data). Ela é permitida quando "
                     "nenhum exemplar está disponível e ao menos um está emprestado.",
               "A regra fala em \"exemplar já emprestado\", mas a entidade liga a reserva ao livro. Se houver exemplar livre, o membro deve emprestar."],
              ["P3", "Exemplar com estado <i>Danificado</i> não pode ser emprestado.",
               "Dá uso ao atributo \"estado de conservação\" da especificação."],
              ["P4", "Foi criada a classe <b>Multa</b> (valor, dias de atraso, paga).",
               "A multa tem valor e ciclo de vida próprios; não está na lista de entidades do professor, por isso é registrada como acréscimo."],
              ["P5", "Numeração dos casos de uso (UC01 a UC07) reconstruída a partir dos cenários do TP1.",
               "Ajustar aos identificadores exatos do TP1, se forem diferentes."]],
             [1.0 * cm, 9.0 * cm, 7.2 * cm]),
      PageBreak()]

# ---------------- 2. Diagrama de classes ----------------
e += [Paragraph("2. Diagrama de classes", H1),
      figura("01-diagrama-classes.png", altura=22.5 * cm,
             legenda="Figura 1 - Diagrama de classes do domínio (versão final, após reconciliação com o código)."),
      PageBreak(),
      Paragraph("2.1 Classes e responsabilidades", H2),
      tabela([["Classe", "Responsabilidade"],
              ["Livro", "Título, autor, ISBN. Compõe seus Exemplares (0..*). Responde se há exemplar disponível/emprestado e se casa com um termo de busca."],
              ["Exemplar", "Código de patrimônio, estado de conservação, vínculo ao Livro e situação (emprestado/disponível). Criado somente por Livro."],
              ["Membro (abstrata)", "Nome, matrícula e tipo. Define prazo e limite de empréstimos (valores padrão das regras de negócio)."],
              ["Aluno, Professor, Funcionario", "Especializações de Membro; cada uma informa seu <i>Tipo</i> (polimorfismo)."],
              ["Emprestimo", "Liga Exemplar e Membro; guarda retirada, prazo e devolução; calcula dias de atraso; pode possuir uma Multa."],
              ["Multa", "Dias de atraso, valor por dia, valor total e situação de pagamento. Nasce de um Emprestimo devolvido com atraso."],
              ["Reserva", "Liga Livro e Membro com data; pode ser atendida ou cancelada."],
              ["Biblioteca", "Fachada do domínio: guarda as coleções e aplica as regras (cadastros, consulta, empréstimo, devolução, multa, reserva)."],
              ["RegrasBiblioteca", "Constantes das regras de negócio (14 dias, limite 3, multa por dia)."],
              ["Menu", "Fronteira de console; delega tudo à Biblioteca e trata entradas inválidas."]],
             [4.2 * cm, 13.0 * cm]),
      Paragraph("2.2 Relacionamentos", H2),
      Paragraph("<b>Herança:</b> Membro (abstrata) para Aluno, Professor e Funcionario. <b>Composição:</b> Livro-Exemplar (o exemplar não existe sem o livro), "
                "Emprestimo-Multa, e Biblioteca com Livro, Membro, Emprestimo e Reserva. <b>Agregação:</b> Biblioteca-Multa. "
                "<b>Associação:</b> Emprestimo para Exemplar e Membro; Reserva para Livro e Membro; Menu para Biblioteca. "
                "<b>Polimorfismo:</b> a propriedade abstrata <i>Tipo</i> e as propriedades virtuais <i>PrazoEmprestimoDias</i> e "
                "<i>LimiteEmprestimos</i> são resolvidas pelo tipo real do membro. Hoje os três tipos seguem os mesmos valores das regras de "
                "referência; a estrutura permite diferenciá-los sem alterar Biblioteca.", P),
      figura("02-excecoes.png", altura=6 * cm, legenda="Figura 2 - Hierarquia de exceções do domínio."),
      PageBreak()]

# ---------------- 3. Casos de uso ----------------
e += [Paragraph("3. Rastreabilidade: casos de uso do TP1 para o modelo de classes", H1),
      tabela([["Caso de uso", "Ator", "Classes e operações que o realizam"],
              ["UC01 Consultar acervo", "Membro", "Biblioteca.ConsultarAcervo, Livro.Corresponde, Livro.Exemplares"],
              ["UC02 Cadastrar livro e exemplar", "Bibliotecário", "Biblioteca.CadastrarLivro, Biblioteca.CadastrarExemplar, Livro.AdicionarExemplar"],
              ["UC03 Cadastrar membro", "Bibliotecário", "Biblioteca.CadastrarMembro, Membro e subclasses"],
              ["UC04 Realizar empréstimo", "Bibliotecário / Membro", "Biblioteca.RealizarEmprestimo, Exemplar.Disponivel, Membro.LimiteEmprestimos, Emprestimo (ver Figuras 3 e 6)"],
              ["UC05 Registrar devolução", "Bibliotecário / Membro", "Biblioteca.RealizarDevolucao, Emprestimo.RegistrarDevolucao, Exemplar.MarcarDevolvido (Figuras 4 e 7)"],
              ["UC06 Aplicar multa por atraso (incluído em UC05)", "Bibliotecário", "Biblioteca.AplicarMulta, Emprestimo.DiasAtraso, Multa (Figuras 4 e 7)"],
              ["UC07 Reservar livro", "Membro", "Biblioteca.ReservarLivro, Livro.TemExemplarDisponivel/Emprestado, Reserva (Figuras 5 e 8)"]],
             [4.6 * cm, 3.2 * cm, 9.4 * cm]),
      Spacer(1, 0.4 * cm),
      Paragraph("Todo caso de uso tem ao menos uma operação pública em Biblioteca e nenhuma operação do modelo ficou sem caso de uso associado.", P),
      PageBreak()]

# ---------------- 4. Sequência ----------------
e += [Paragraph("4. Diagramas de sequência", H1),
      Paragraph("Cada cenário principal do TP1 foi detalhado em um diagrama de sequência, incluindo os fluxos de exceção.", P),
      figura("03-sequencia-emprestimo.png", altura=11.5 * cm, legenda="Figura 3 - Cenário 1: realizar empréstimo."),
      Spacer(1, 0.5 * cm),
      figura("04-sequencia-devolucao-multa.png", altura=11.5 * cm, legenda="Figura 4 - Cenário 2: devolução com multa por atraso."),
      PageBreak(),
      figura("05-sequencia-reserva.png", altura=12 * cm, legenda="Figura 5 - Cenário 3: reservar livro."),
      PageBreak()]

# ---------------- 5. Comunicação ----------------
e += [Paragraph("5. Diagramas de comunicação", H1),
      Paragraph("Mesma interação dos diagramas de sequência, na notação de comunicação: os objetos são ligados por mensagens numeradas "
                "(a numeração decimal indica o aninhamento das chamadas).", P),
      figura("06-comunicacao-emprestimo.png", altura=9.5 * cm, legenda="Figura 6 - Comunicação do cenário 1 (empréstimo)."),
      Spacer(1, 0.4 * cm),
      figura("07-comunicacao-devolucao-multa.png", altura=9.5 * cm, legenda="Figura 7 - Comunicação do cenário 2 (devolução com multa)."),
      PageBreak(),
      figura("08-comunicacao-reserva.png", altura=9.5 * cm, legenda="Figura 8 - Comunicação do cenário 3 (reserva)."),
      PageBreak()]

# ---------------- 6. Implementação ----------------
e += [Paragraph("6. Decisões de implementação", H1),
      tabela([["Requisito do TP2", "Como foi atendido"],
              ["Construtores e encapsulamento", "Atributos somente leitura (<i>get</i> público, <i>set</i> privado). Construtores de Exemplar, Emprestimo, Multa e Reserva são <i>internal</i>: "
               "só Livro e Biblioteca criam esses objetos, preservando as composições do diagrama. Coleções internas são <i>private</i> e expostas como <i>IReadOnlyList</i>."],
              ["Herança e polimorfismo", "Membro abstrata com Aluno, Professor e Funcionario; <i>Tipo</i> abstrato e <i>PrazoEmprestimoDias</i>/<i>LimiteEmprestimos</i> virtuais. "
               "<i>Biblioteca.CadastrarMembro</i> instancia o subtipo correto; o código cliente trabalha apenas com Membro. Exceções também formam hierarquia."],
              ["Tratamento de exceções", "Sete exceções de domínio derivadas de BibliotecaException (dado inválido, não encontrado, duplicado, exemplar indisponível, limite excedido, reserva não permitida). "
               "O Menu captura BibliotecaException (mensagem ao usuário), FormatException (data/opção inválida) e Exception (o programa não encerra por erro inesperado)."],
              ["Arrays e coleções", "<i>Dictionary</i> por ISBN, patrimônio e matrícula (busca O(1)); <i>List</i> para exemplares de um livro, empréstimos, reservas e multas "
               "(ordem cronológica, útil para a fila de reservas); array <i>string[]</i> para as opções do menu; <i>Enum.GetValues</i> para listas de tipos."],
              ["Execução", "<i>dotnet run</i> abre o menu interativo; <i>dotnet run -- --demo</i> executa os três cenários com datas fixas e mostra as exceções."]],
             [4.2 * cm, 13.0 * cm]),
      PageBreak()]

# ---------------- 7. Rastreabilidade ----------------
e += [Paragraph("7. Relatório de rastreabilidade modelo-código", H1),
      Paragraph("<b>Método:</b> o código foi escrito a partir do diagrama de classes (versão 1). Em seguida, o script <i>tools/verificar_rastreabilidade.py</i> comparou "
                "automaticamente as classes e os membros do diagrama com o código-fonte, e o programa foi executado com <i>--demo</i> para conferir o comportamento "
                "contra os diagramas de sequência. Onde havia divergência, o diagrama foi atualizado antes (regra de ouro do TP2) ou a decisão foi registrada.", P),
      Paragraph("7.1 Classe do diagrama para implementação", H2),
      tabela([["Classe do diagrama", "Arquivo em src/", "Situação"],
              ["TipoMembro, EstadoConservacao", "Dominio/Enums.cs", "Conforme"],
              ["RegrasBiblioteca", "Dominio/RegrasBiblioteca.cs", "Conforme"],
              ["Livro", "Dominio/Livro.cs", "Conforme (+ ToString, ver D3)"],
              ["Exemplar", "Dominio/Exemplar.cs", "Conforme (+ ToString)"],
              ["Membro, Aluno, Professor, Funcionario", "Dominio/Membro.cs", "Conforme após D1"],
              ["Emprestimo", "Dominio/Emprestimo.cs", "Conforme (+ ToString)"],
              ["Multa", "Dominio/Multa.cs", "Conforme (+ ToString)"],
              ["Reserva", "Dominio/Reserva.cs", "Conforme (+ ToString)"],
              ["Biblioteca", "Servicos/Biblioteca.cs", "Conforme após D2"],
              ["Menu", "Interface/Menu.cs", "Conforme na interface pública (ver D4)"],
              ["Hierarquia de exceções (Fig. 2)", "Excecoes/BibliotecaExcecoes.cs", "Conforme"],
              ["(fora do modelo) Demonstracao", "Interface/Demonstracao.cs", "Apoio, ver D5"]],
             [6.0 * cm, 6.0 * cm, 5.2 * cm]),
      Paragraph("7.2 Divergências encontradas e decisões", H2),
      tabela([["Id", "Divergência", "Decisão"],
              ["D1", "O código exige construtor e a propriedade <i>Tipo</i> em Aluno, Professor e Funcionario; a versão 1 do diagrama mostrava essas classes vazias.",
               "<b>Diagrama alterado</b>: incluídos construtor e Tipo nas três classes."],
              ["D2", "Biblioteca recebe o nome pelo construtor; a versão 1 do diagrama não o mostrava.",
               "<b>Diagrama alterado</b>: incluído <i>+Biblioteca(nome)</i>."],
              ["D3", "Seis classes sobrescrevem <i>ToString()</i> (exibição no console); o diagrama não lista.",
               "<b>Mantido</b>: por convenção, sobrescritas de System.Object não aparecem no diagrama (não alteram o modelo)."],
              ["D4", "Menu tem um método privado por opção do menu e auxiliares de leitura de entrada; o diagrama mostra só a interface pública (Menu, Executar).",
               "<b>Mantido</b>: Menu é fronteira; detalhes privados de interface não fazem parte do modelo de domínio."],
              ["D5", "A classe <i>Demonstracao</i> (dados iniciais e modo --demo) não está no diagrama.",
               "<b>Mantido</b>: classe de apoio a testes/demonstração, sem papel no domínio."],
              ["D6", "Interpretação da regra de reserva (P2): a especificação cita \"exemplar\", mas a entidade Reserva liga livro e membro.",
               "<b>Decisão de especificação</b>: reserva no nível do Livro, permitida só se não há exemplar disponível e há ao menos um emprestado."],
              ["D7", "Classe Multa (P4), valor da multa (P1) e bloqueio de exemplar danificado (P3) não vêm da especificação.",
               "<b>Acréscimos registrados</b> como premissas; já constam no diagrama e no código."]],
             [1.0 * cm, 9.0 * cm, 7.2 * cm]),
      Paragraph("<b>Resultado da verificação:</b> nenhuma classe ou membro do modelo sem correspondente no código; diferenças restantes limitadas a D3, D4 e D5 "
                "(intencionais). A execução com <i>--demo</i> confirmou o comportamento previsto nos diagramas de sequência.", P)]

SimpleDocTemplate(str(saida), pagesize=A4, leftMargin=1.9 * cm, rightMargin=1.9 * cm, topMargin=1.8 * cm, bottomMargin=1.8 * cm,
                  title=f"TP2 - {NOME} - {DISC}", author=NOME).build(e, onFirstPage=rodape, onLaterPages=rodape)
print("PDF gerado:", saida)
