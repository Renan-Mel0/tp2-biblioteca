using System.Text.RegularExpressions;
using BibliotecaUniversitaria.Excecoes;

namespace BibliotecaUniversitaria.Dominio;

public class Livro
{
    private readonly List<Exemplar> _exemplares = new();

    public string Titulo { get; }
    public string Autor { get; }
    public string Isbn { get; }

    public IReadOnlyList<Exemplar> Exemplares => _exemplares;
    public bool TemExemplarDisponivel => _exemplares.Any(e => e.Disponivel);
    public bool TemExemplarEmprestado => _exemplares.Any(e => e.Emprestado);

    public Livro(string titulo, string autor, string isbn)
    {
        if (string.IsNullOrWhiteSpace(titulo)) throw new DadoInvalidoException("O título é obrigatório.");
        if (string.IsNullOrWhiteSpace(autor)) throw new DadoInvalidoException("O autor é obrigatório.");
        string normalizado = NormalizarIsbn(isbn);
        if (!Regex.IsMatch(normalizado, @"^(\d{9}[\dX]|\d{13})$"))
            throw new DadoInvalidoException("ISBN inválido: informe 10 ou 13 dígitos.");

        Titulo = titulo.Trim();
        Autor = autor.Trim();
        Isbn = normalizado;
    }

    public Exemplar AdicionarExemplar(string codigoPatrimonio, EstadoConservacao estado)
    {
        if (string.IsNullOrWhiteSpace(codigoPatrimonio))
            throw new DadoInvalidoException("O código de patrimônio é obrigatório.");
        var exemplar = new Exemplar(this, codigoPatrimonio.Trim(), estado);
        _exemplares.Add(exemplar);
        return exemplar;
    }

    /// <summary>Busca por trecho do título, autor ou ISBN (sem diferenciar maiúsculas).</summary>
    public bool Corresponde(string termo)
    {
        if (string.IsNullOrWhiteSpace(termo)) return true;
        termo = termo.Trim();
        return Titulo.Contains(termo, StringComparison.OrdinalIgnoreCase)
            || Autor.Contains(termo, StringComparison.OrdinalIgnoreCase)
            || Isbn.Contains(NormalizarIsbn(termo), StringComparison.OrdinalIgnoreCase);
    }

    public static string NormalizarIsbn(string? isbn) =>
        (isbn ?? string.Empty).Replace("-", "").Replace(" ", "").ToUpperInvariant();

    public override string ToString() => $"{Titulo} — {Autor} (ISBN {Isbn})";
}
