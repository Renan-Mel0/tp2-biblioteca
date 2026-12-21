namespace BibliotecaUniversitaria.Dominio;

public class Multa
{
    public Emprestimo Emprestimo { get; }
    public int DiasAtraso { get; }
    public decimal ValorPorDia { get; }
    public bool Paga { get; private set; }

    public decimal Valor => DiasAtraso * ValorPorDia;

    internal Multa(Emprestimo emprestimo, int diasAtraso, decimal valorPorDia)
    {
        Emprestimo = emprestimo;
        DiasAtraso = diasAtraso;
        ValorPorDia = valorPorDia;
    }

    public void RegistrarPagamento() => Paga = true;

    public override string ToString() =>
        $"{Emprestimo.Membro.Nome}: {DiasAtraso} dia(s) de atraso = R$ {Valor:0.00}{(Paga ? " (paga)" : " (pendente)")}";
}
