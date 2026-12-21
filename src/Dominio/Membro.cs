using BibliotecaUniversitaria.Excecoes;

namespace BibliotecaUniversitaria.Dominio;

public abstract class Membro
{
    public string Nome { get; }
    public string Matricula { get; }

    /// <summary>Cada subclasse informa o seu tipo (polimorfismo).</summary>
    public abstract TipoMembro Tipo { get; }

    // Pontos de extensão: por padrão seguem as regras de referência (14 dias / 3 empréstimos).
    public virtual int PrazoEmprestimoDias => RegrasBiblioteca.PrazoPadraoDias;
    public virtual int LimiteEmprestimos => RegrasBiblioteca.LimiteEmprestimosSimultaneos;

    protected Membro(string nome, string matricula)
    {
        if (string.IsNullOrWhiteSpace(nome)) throw new DadoInvalidoException("O nome é obrigatório.");
        if (string.IsNullOrWhiteSpace(matricula)) throw new DadoInvalidoException("A matrícula é obrigatória.");
        Nome = nome.Trim();
        Matricula = matricula.Trim();
    }

    public string Descricao() => $"{Tipo}: {Nome} (matrícula {Matricula})";

    public override string ToString() => Descricao();
}

public class Aluno : Membro
{
    public Aluno(string nome, string matricula) : base(nome, matricula) { }
    public override TipoMembro Tipo => TipoMembro.Aluno;
}

public class Professor : Membro
{
    public Professor(string nome, string matricula) : base(nome, matricula) { }
    public override TipoMembro Tipo => TipoMembro.Professor;
}

public class Funcionario : Membro
{
    public Funcionario(string nome, string matricula) : base(nome, matricula) { }
    public override TipoMembro Tipo => TipoMembro.Funcionario;
}
