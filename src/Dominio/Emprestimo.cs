using BibliotecaUniversitaria.Excecoes;

namespace BibliotecaUniversitaria.Dominio;

public class Emprestimo
{
    public Exemplar Exemplar { get; }
    public Membro Membro { get; }
    public DateTime DataRetirada { get; }
    public DateTime PrazoDevolucao { get; }
    public DateTime? DataDevolucao { get; private set; }
    public Multa? Multa { get; private set; }

    public bool Ativo => DataDevolucao is null;

    internal Emprestimo(Exemplar exemplar, Membro membro, DateTime dataRetirada)
    {
        Exemplar = exemplar;
        Membro = membro;
        DataRetirada = dataRetirada.Date;
        PrazoDevolucao = DataRetirada.AddDays(membro.PrazoEmprestimoDias);
    }

    /// <summary>Dias corridos de atraso em relação à data de referência (0 se no prazo).</summary>
    public int DiasAtraso(DateTime referencia) =>
        Math.Max(0, (referencia.Date - PrazoDevolucao.Date).Days);

    internal void RegistrarDevolucao(DateTime data)
    {
        if (!Ativo) throw new DadoInvalidoException("Este empréstimo já foi devolvido.");
        if (data.Date < DataRetirada)
            throw new DadoInvalidoException("A data de devolução não pode ser anterior à retirada.");
        DataDevolucao = data.Date;
    }

    internal void AnexarMulta(Multa multa) => Multa = multa;

    public override string ToString() =>
        $"{Exemplar.Livro.Titulo} [{Exemplar.CodigoPatrimonio}] -> {Membro.Nome} | retirada {DataRetirada:dd/MM/yyyy}, prazo {PrazoDevolucao:dd/MM/yyyy}"
        + (Ativo ? "" : $", devolvido {DataDevolucao:dd/MM/yyyy}");
}
