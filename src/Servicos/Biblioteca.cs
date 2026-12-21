using BibliotecaUniversitaria.Dominio;
using BibliotecaUniversitaria.Excecoes;

namespace BibliotecaUniversitaria.Servicos;

/// <summary>Fachada do domínio: guarda as coleções e aplica as regras de negócio.</summary>
public class Biblioteca
{
    private readonly Dictionary<string, Livro> _acervo = new();
    private readonly Dictionary<string, Exemplar> _exemplares = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, Membro> _membros = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<Emprestimo> _emprestimos = new();
    private readonly List<Reserva> _reservas = new();
    private readonly List<Multa> _multas = new();

    public string Nome { get; }

    public IReadOnlyList<Emprestimo> Emprestimos => _emprestimos;
    public IReadOnlyList<Reserva> Reservas => _reservas;
    public IReadOnlyList<Multa> Multas => _multas;

    public Biblioteca(string nome) => Nome = nome;

    // ---------------- Cadastros ----------------

    public Livro CadastrarLivro(string titulo, string autor, string isbn)
    {
        var livro = new Livro(titulo, autor, isbn);
        if (_acervo.ContainsKey(livro.Isbn))
            throw new CadastroDuplicadoException($"Já existe um livro com o ISBN {livro.Isbn}.");
        _acervo.Add(livro.Isbn, livro);
        return livro;
    }

    public Exemplar CadastrarExemplar(string isbn, string codigoPatrimonio, EstadoConservacao estado)
    {
        var livro = BuscarLivro(isbn);
        string codigo = (codigoPatrimonio ?? string.Empty).Trim();
        if (_exemplares.ContainsKey(codigo))
            throw new CadastroDuplicadoException($"Já existe um exemplar com o patrimônio {codigo}.");
        var exemplar = livro.AdicionarExemplar(codigo, estado);
        _exemplares.Add(exemplar.CodigoPatrimonio, exemplar);
        return exemplar;
    }

    public Membro CadastrarMembro(TipoMembro tipo, string nome, string matricula)
    {
        Membro membro = tipo switch
        {
            TipoMembro.Aluno => new Aluno(nome, matricula),
            TipoMembro.Professor => new Professor(nome, matricula),
            TipoMembro.Funcionario => new Funcionario(nome, matricula),
            _ => throw new DadoInvalidoException("Tipo de membro inválido.")
        };
        if (_membros.ContainsKey(membro.Matricula))
            throw new CadastroDuplicadoException($"Já existe um membro com a matrícula {membro.Matricula}.");
        _membros.Add(membro.Matricula, membro);
        return membro;
    }

    // ---------------- Consultas ----------------

    public IReadOnlyList<Livro> ConsultarAcervo(string? termo = null) =>
        _acervo.Values.Where(l => l.Corresponde(termo ?? string.Empty))
                      .OrderBy(l => l.Titulo, StringComparer.OrdinalIgnoreCase)
                      .ToList();

    public Livro BuscarLivro(string isbn) =>
        _acervo.TryGetValue(Livro.NormalizarIsbn(isbn), out var livro)
            ? livro
            : throw new EntidadeNaoEncontradaException($"Livro com ISBN '{isbn}' não encontrado.");

    public Membro BuscarMembro(string matricula) =>
        _membros.TryGetValue((matricula ?? string.Empty).Trim(), out var membro)
            ? membro
            : throw new EntidadeNaoEncontradaException($"Membro com matrícula '{matricula}' não encontrado.");

    public Exemplar BuscarExemplar(string codigoPatrimonio) =>
        _exemplares.TryGetValue((codigoPatrimonio ?? string.Empty).Trim(), out var exemplar)
            ? exemplar
            : throw new EntidadeNaoEncontradaException($"Exemplar '{codigoPatrimonio}' não encontrado.");

    public IReadOnlyList<Emprestimo> EmprestimosAtivosDe(string matricula) =>
        _emprestimos.Where(e => e.Ativo && e.Membro.Matricula.Equals(matricula?.Trim(), StringComparison.OrdinalIgnoreCase))
                    .ToList();

    // ---------------- Empréstimo ----------------

    public Emprestimo RealizarEmprestimo(string matricula, string codigoPatrimonio, DateTime? data = null)
    {
        var membro = BuscarMembro(matricula);
        var exemplar = BuscarExemplar(codigoPatrimonio);

        if (!exemplar.Disponivel)
            throw new ExemplarIndisponivelException(
                exemplar.Emprestado
                    ? $"O exemplar {exemplar.CodigoPatrimonio} já está emprestado."
                    : $"O exemplar {exemplar.CodigoPatrimonio} está danificado e não pode ser emprestado.");

        int ativos = EmprestimosAtivosDe(membro.Matricula).Count;
        if (ativos >= membro.LimiteEmprestimos)
            throw new LimiteEmprestimosExcedidoException(
                $"{membro.Nome} já possui {ativos} empréstimo(s) ativo(s); o limite é {membro.LimiteEmprestimos}.");

        var emprestimo = new Emprestimo(exemplar, membro, data ?? DateTime.Today);
        exemplar.MarcarEmprestado();
        _emprestimos.Add(emprestimo);

        // Se o membro tinha reserva ativa deste livro, ela é atendida.
        _reservas.FirstOrDefault(r => r.Ativa && r.Membro == membro && r.Livro == exemplar.Livro)?.Atender();

        return emprestimo;
    }

    // ---------------- Devolução e multa ----------------

    public Emprestimo RealizarDevolucao(string codigoPatrimonio, DateTime? data = null)
    {
        var exemplar = BuscarExemplar(codigoPatrimonio);
        var emprestimo = _emprestimos.FirstOrDefault(e => e.Ativo && e.Exemplar == exemplar)
            ?? throw new EntidadeNaoEncontradaException(
                $"Não há empréstimo ativo para o exemplar {exemplar.CodigoPatrimonio}.");

        emprestimo.RegistrarDevolucao(data ?? DateTime.Today);
        exemplar.MarcarDevolvido();
        AplicarMulta(emprestimo);
        return emprestimo;
    }

    private Multa? AplicarMulta(Emprestimo emprestimo)
    {
        int dias = emprestimo.DiasAtraso(emprestimo.DataDevolucao!.Value);
        if (dias <= 0) return null;

        var multa = new Multa(emprestimo, dias, RegrasBiblioteca.MultaPorDia);
        emprestimo.AnexarMulta(multa);
        _multas.Add(multa);
        return multa;
    }

    // ---------------- Reserva ----------------

    public Reserva ReservarLivro(string isbn, string matricula, DateTime? data = null)
    {
        var livro = BuscarLivro(isbn);
        var membro = BuscarMembro(matricula);

        if (livro.TemExemplarDisponivel)
            throw new ReservaNaoPermitidaException(
                "Há exemplar disponível deste livro; faça o empréstimo em vez de reservar.");
        if (!livro.TemExemplarEmprestado)
            throw new ReservaNaoPermitidaException(
                "A reserva só é permitida quando o livro já está emprestado.");
        if (_reservas.Any(r => r.Ativa && r.Livro == livro && r.Membro == membro))
            throw new ReservaNaoPermitidaException($"{membro.Nome} já possui reserva ativa deste livro.");
        if (_emprestimos.Any(e => e.Ativo && e.Membro == membro && e.Exemplar.Livro == livro))
            throw new ReservaNaoPermitidaException($"{membro.Nome} já está com um exemplar deste livro.");

        var reserva = new Reserva(livro, membro, data ?? DateTime.Today);
        _reservas.Add(reserva);
        return reserva;
    }

    /// <summary>Primeira reserva ativa (ordem de chegada) do livro, ou null.</summary>
    public Reserva? ProximaReservaDe(Livro livro) =>
        _reservas.Where(r => r.Ativa && r.Livro == livro).OrderBy(r => r.DataReserva).FirstOrDefault();
}
