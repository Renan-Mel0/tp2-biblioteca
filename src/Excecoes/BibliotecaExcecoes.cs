namespace BibliotecaUniversitaria.Excecoes;

/// <summary>Exceção base de todas as falhas de regra de negócio do sistema.</summary>
public class BibliotecaException : Exception
{
    public BibliotecaException(string mensagem) : base(mensagem) { }
}

/// <summary>Dado de entrada nulo, vazio ou em formato inválido.</summary>
public class DadoInvalidoException : BibliotecaException
{
    public DadoInvalidoException(string mensagem) : base(mensagem) { }
}

/// <summary>Livro, membro, exemplar ou empréstimo não localizado.</summary>
public class EntidadeNaoEncontradaException : BibliotecaException
{
    public EntidadeNaoEncontradaException(string mensagem) : base(mensagem) { }
}

/// <summary>Tentativa de cadastrar algo que já existe (ISBN, matrícula ou patrimônio).</summary>
public class CadastroDuplicadoException : BibliotecaException
{
    public CadastroDuplicadoException(string mensagem) : base(mensagem) { }
}

/// <summary>Exemplar já emprestado ou danificado.</summary>
public class ExemplarIndisponivelException : BibliotecaException
{
    public ExemplarIndisponivelException(string mensagem) : base(mensagem) { }
}

/// <summary>Membro já atingiu o limite de empréstimos simultâneos.</summary>
public class LimiteEmprestimosExcedidoException : BibliotecaException
{
    public LimiteEmprestimosExcedidoException(string mensagem) : base(mensagem) { }
}

/// <summary>Reserva que viola as regras (há exemplar disponível, duplicada etc.).</summary>
public class ReservaNaoPermitidaException : BibliotecaException
{
    public ReservaNaoPermitidaException(string mensagem) : base(mensagem) { }
}
