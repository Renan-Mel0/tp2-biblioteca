# Roteiro do vídeo (até 5 min) - webcam + tela

1. (0:00-0:30) Apresente-se (nome, disciplina) e diga o objetivo: modelar e implementar o sistema de biblioteca.
2. (0:30-1:45) Mostre o diagrama de classes: Livro/Exemplar (composição), Membro abstrata com 3 subclasses (herança), Emprestimo/Multa/Reserva, Biblioteca como fachada.
3. (1:45-2:30) Mostre 1 diagrama de sequência (devolução com multa) e o de comunicação equivalente; explique que é a mesma interação em outra notação.
4. (2:30-4:15) No terminal: `dotnet run -- --demo`. Comente: prazo de 14 dias, bloqueio do 4º empréstimo, multa de 5 dias, reserva negada/aceita, exceções tratadas. Se der tempo, rode o menu e faça uma devolução com data errada para mostrar a FormatException tratada.
5. (4:15-5:00) Abra `Membro.cs` (polimorfismo) e `Biblioteca.cs` (coleções + exceções) e feche citando o relatório de rastreabilidade: divergências D1 e D2 mudaram o diagrama.
