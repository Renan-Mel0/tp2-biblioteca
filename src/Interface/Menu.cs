using System.Globalization;
using BibliotecaUniversitaria.Dominio;
using BibliotecaUniversitaria.Excecoes;
using BibliotecaUniversitaria.Servicos;

namespace BibliotecaUniversitaria.Interface;

/// <summary>Fronteira do sistema: menu de console que delega tudo à Biblioteca.</summary>
public class Menu
{
    private readonly Biblioteca _biblioteca;

    public Menu(Biblioteca biblioteca) => _biblioteca = biblioteca;

    private static readonly string[] Opcoes =
    {
        "1 - Consultar acervo", "2 - Cadastrar livro", "3 - Cadastrar exemplar", "4 - Cadastrar membro",
        "5 - Realizar empréstimo", "6 - Registrar devolução", "7 - Reservar livro",
        "8 - Listar empréstimos ativos", "9 - Listar multas", "0 - Sair"
    };

    public void Executar()
    {
        bool sair = false;
        while (!sair)
        {
            Console.WriteLine($"\n=== {_biblioteca.Nome} ===");
            foreach (var o in Opcoes) Console.WriteLine(o);
            string opcao = Ler("Opção");

            try
            {
                switch (opcao)
                {
                    case "1": Consultar(); break;
                    case "2": CadastrarLivro(); break;
                    case "3": CadastrarExemplar(); break;
                    case "4": CadastrarMembro(); break;
                    case "5": Emprestar(); break;
                    case "6": Devolver(); break;
                    case "7": Reservar(); break;
                    case "8": ListarEmprestimos(); break;
                    case "9": ListarMultas(); break;
                    case "0": sair = true; break;
                    default: Console.WriteLine("Opção inválida."); break;
                }
            }
            catch (BibliotecaException ex)   // regra de negócio violada
            {
                Console.WriteLine($"[Erro] {ex.Message}");
            }
            catch (FormatException ex)       // entrada em formato inesperado
            {
                Console.WriteLine($"[Entrada inválida] {ex.Message}");
            }
            catch (Exception ex)             // último recurso: o programa não deve cair
            {
                Console.WriteLine($"[Erro inesperado] {ex.Message}");
            }
        }
    }

    private void Consultar()
    {
        var livros = _biblioteca.ConsultarAcervo(Ler("Termo (título, autor ou ISBN; vazio = todos)"));
        if (livros.Count == 0) { Console.WriteLine("Nenhum livro encontrado."); return; }
        foreach (var l in livros)
        {
            Console.WriteLine(l);
            foreach (var e in l.Exemplares) Console.WriteLine($"    - {e}");
        }
    }

    private void CadastrarLivro()
    {
        var l = _biblioteca.CadastrarLivro(Ler("Título"), Ler("Autor"), Ler("ISBN"));
        Console.WriteLine($"Livro cadastrado: {l}");
    }

    private void CadastrarExemplar()
    {
        var estado = LerEnum<EstadoConservacao>("Estado de conservação");
        var e = _biblioteca.CadastrarExemplar(Ler("ISBN do livro"), Ler("Código de patrimônio"), estado);
        Console.WriteLine($"Exemplar cadastrado: {e}");
    }

    private void CadastrarMembro()
    {
        var tipo = LerEnum<TipoMembro>("Tipo");
        var m = _biblioteca.CadastrarMembro(tipo, Ler("Nome"), Ler("Matrícula"));
        Console.WriteLine($"Membro cadastrado: {m.Descricao()}");
    }

    private void Emprestar()
    {
        var e = _biblioteca.RealizarEmprestimo(Ler("Matrícula"), Ler("Código do exemplar"), LerData("Data de retirada"));
        Console.WriteLine($"Empréstimo registrado. Devolver até {e.PrazoDevolucao:dd/MM/yyyy}.");
    }

    private void Devolver()
    {
        var e = _biblioteca.RealizarDevolucao(Ler("Código do exemplar"), LerData("Data de devolução"));
        Console.WriteLine("Devolução registrada.");
        if (e.Multa != null) Console.WriteLine($"Multa aplicada: {e.Multa}");
        var proxima = _biblioteca.ProximaReservaDe(e.Exemplar.Livro);
        if (proxima != null) Console.WriteLine($"Aviso: há reserva ativa de {proxima.Membro.Nome} para este livro.");
    }

    private void Reservar()
    {
        var r = _biblioteca.ReservarLivro(Ler("ISBN"), Ler("Matrícula"), LerData("Data da reserva"));
        Console.WriteLine($"Reserva registrada: {r}");
    }

    private void ListarEmprestimos()
    {
        var ativos = _biblioteca.Emprestimos.Where(e => e.Ativo).ToList();
        if (ativos.Count == 0) Console.WriteLine("Nenhum empréstimo ativo.");
        ativos.ForEach(e => Console.WriteLine(e));
    }

    private void ListarMultas()
    {
        if (_biblioteca.Multas.Count == 0) Console.WriteLine("Nenhuma multa registrada.");
        foreach (var m in _biblioteca.Multas) Console.WriteLine(m);
    }

    // ---------------- Entrada de dados ----------------

    private static string Ler(string rotulo)
    {
        Console.Write($"{rotulo}: ");
        return Console.ReadLine() ?? throw new EndOfStreamException("Entrada encerrada.");
    }

    private static DateTime? LerData(string rotulo)
    {
        string s = Ler($"{rotulo} (dd/MM/aaaa; vazio = hoje)");
        if (string.IsNullOrWhiteSpace(s)) return null;
        if (!DateTime.TryParseExact(s.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
            throw new FormatException("Use a data no formato dd/MM/aaaa.");
        return d;
    }

    private static T LerEnum<T>(string rotulo) where T : struct, Enum
    {
        var valores = Enum.GetValues<T>();
        string lista = string.Join(", ", valores.Select((v, i) => $"{i + 1}={v}"));
        string s = Ler($"{rotulo} ({lista})");
        if (int.TryParse(s, out int n) && n >= 1 && n <= valores.Length) return valores[n - 1];
        if (Enum.TryParse<T>(s, true, out var v2) && Enum.IsDefined(v2)) return v2;
        throw new FormatException("Opção inválida.");
    }
}
