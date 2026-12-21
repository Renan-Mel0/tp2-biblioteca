namespace BibliotecaUniversitaria.Dominio;

public class Exemplar
{
    public string CodigoPatrimonio { get; }
    public EstadoConservacao Estado { get; private set; }
    public Livro Livro { get; }
    public bool Emprestado { get; private set; }

    /// <summary>Disponível = não emprestado e não danificado.</summary>
    public bool Disponivel => !Emprestado && Estado != EstadoConservacao.Danificado;

    // Construtor interno: exemplares só nascem via Livro.AdicionarExemplar (composição).
    internal Exemplar(Livro livro, string codigoPatrimonio, EstadoConservacao estado)
    {
        Livro = livro;
        CodigoPatrimonio = codigoPatrimonio;
        Estado = estado;
    }

    public void AtualizarEstado(EstadoConservacao novo) => Estado = novo;

    internal void MarcarEmprestado() => Emprestado = true;
    internal void MarcarDevolvido() => Emprestado = false;

    public override string ToString() => $"{CodigoPatrimonio} [{Estado}]{(Emprestado ? " (emprestado)" : "")}";
}
