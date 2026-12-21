using System.Text;
using BibliotecaUniversitaria.Interface;
using BibliotecaUniversitaria.Servicos;

Console.OutputEncoding = Encoding.UTF8;

var biblioteca = new Biblioteca("Biblioteca Universitária");
Demonstracao.CarregarDadosIniciais(biblioteca);

if (args.Contains("--demo"))
    Demonstracao.Executar(biblioteca);
else
    new Menu(biblioteca).Executar();
