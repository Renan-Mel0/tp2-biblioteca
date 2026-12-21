namespace BibliotecaUniversitaria.Dominio;

public class Reserva
{
    public Livro Livro { get; }
    public Membro Membro { get; }
    public DateTime DataReserva { get; }
    public bool Ativa { get; private set; } = true;

    internal Reserva(Livro livro, Membro membro, DateTime data)
    {
        Livro = livro;
        Membro = membro;
        DataReserva = data.Date;
    }

    internal void Atender() => Ativa = false;
    public void Cancelar() => Ativa = false;

    public override string ToString() =>
        $"{Livro.Titulo} reservado por {Membro.Nome} em {DataReserva:dd/MM/yyyy}{(Ativa ? "" : " (encerrada)")}";
}
