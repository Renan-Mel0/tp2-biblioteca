using BibliotecaUniversitaria.Dominio;
using BibliotecaUniversitaria.Excecoes;
using BibliotecaUniversitaria.Servicos;

namespace BibliotecaUniversitaria.Interface;

/// <summary>Dados iniciais e roteiro automático (--demo) dos 3 cenários principais.</summary>
public static class Demonstracao
{
    public static void CarregarDadosIniciais(Biblioteca b)
    {
        b.CadastrarLivro("Engenharia de Software", "Ian Sommerville", "978-8543024974");
        b.CadastrarLivro("Clean Code", "Robert C. Martin", "978-0132350884");
        b.CadastrarLivro("UML Essencial", "Martin Fowler", "978-8577804108");
        b.CadastrarExemplar("9788543024974", "PAT-001", EstadoConservacao.Bom);
        b.CadastrarExemplar("9780132350884", "PAT-002", EstadoConservacao.Novo);
        b.CadastrarExemplar("9780132350884", "PAT-003", EstadoConservacao.Regular);
        b.CadastrarExemplar("9788577804108", "PAT-004", EstadoConservacao.Bom);
        b.CadastrarMembro(TipoMembro.Aluno, "Ana Souza", "A001");
        b.CadastrarMembro(TipoMembro.Professor, "Carlos Lima", "P001");
        b.CadastrarMembro(TipoMembro.Funcionario, "Marta Reis", "F001");
    }

    public static void Executar(Biblioteca b)
    {
        // Polimorfismo: a mesma chamada Descricao() sobre a lista de Membro.
        Titulo("Membros cadastrados (polimorfismo)");
        foreach (var m in new Membro[] { b.BuscarMembro("A001"), b.BuscarMembro("P001"), b.BuscarMembro("F001") })
            Console.WriteLine($"  {m.Descricao()} | prazo {m.PrazoEmprestimoDias} dias | limite {m.LimiteEmprestimos}");

        Titulo("Cenário 1 - Empréstimo (01/12/2026)");
        var e1 = b.RealizarEmprestimo("A001", "PAT-001", new DateTime(2026, 12, 1));
        Console.WriteLine($"  {e1}");
        Tentar("Mesmo exemplar de novo", () => b.RealizarEmprestimo("P001", "PAT-001", new DateTime(2026, 12, 1)));
        b.RealizarEmprestimo("A001", "PAT-002", new DateTime(2026, 12, 1));
        b.RealizarEmprestimo("A001", "PAT-004", new DateTime(2026, 12, 1));
        Tentar("4º empréstimo simultâneo", () => b.RealizarEmprestimo("A001", "PAT-003", new DateTime(2026, 12, 1)));

        Titulo("Cenário 3 - Reserva");
        Tentar("Reservar livro com exemplar disponível (Clean Code)", () => b.ReservarLivro("9780132350884", "P001"));
        b.RealizarEmprestimo("P001", "PAT-003", new DateTime(2026, 12, 2));
        var r = b.ReservarLivro("978-0-13-235088-4", "F001", new DateTime(2026, 12, 3));
        Console.WriteLine($"  {r}");
        Tentar("Reserva duplicada", () => b.ReservarLivro("9780132350884", "F001"));

        Titulo("Cenário 2 - Devolução com multa (prazo 15/12; devolvido 20/12)");
        var dev = b.RealizarDevolucao("PAT-001", new DateTime(2026, 12, 20));
        Console.WriteLine($"  {dev}");
        Console.WriteLine($"  Multa: {dev.Multa}");
        var dev2 = b.RealizarDevolucao("PAT-002", new DateTime(2026, 12, 10));
        Console.WriteLine($"  Devolução no prazo: multa = {(dev2.Multa == null ? "nenhuma" : dev2.Multa.ToString())}");
        var prox = b.ProximaReservaDe(dev2.Exemplar.Livro);
        Console.WriteLine($"  Próxima reserva de '{dev2.Exemplar.Livro.Titulo}': {prox?.Membro.Nome ?? "nenhuma"}");
        Tentar("Devolver exemplar não emprestado", () => b.RealizarDevolucao("PAT-001"));
        Tentar("Matrícula inexistente", () => b.RealizarEmprestimo("X999", "PAT-001"));
    }

    private static void Titulo(string t) => Console.WriteLine($"\n--- {t} ---");

    private static void Tentar(string descricao, Action acao)
    {
        try { acao(); Console.WriteLine($"  {descricao}: OK"); }
        catch (BibliotecaException ex) { Console.WriteLine($"  {descricao} -> {ex.GetType().Name}: {ex.Message}"); }
    }
}
