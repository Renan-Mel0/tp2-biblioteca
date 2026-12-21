namespace BibliotecaUniversitaria.Dominio;

/// <summary>Regras de negócio de referência, centralizadas em um único lugar.</summary>
public static class RegrasBiblioteca
{
    public const int PrazoPadraoDias = 14;
    public const int LimiteEmprestimosSimultaneos = 3;
    /// <summary>Valor por dia corrido de atraso (R$). Premissa: a especificação não fixa o valor.</summary>
    public const decimal MultaPorDia = 1.00m;
}
