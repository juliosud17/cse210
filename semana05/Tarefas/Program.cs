using System;

class Program
{
    static void Main(string[] args)
    {
        Tarefa tarefa = new Tarefa("Samuel Silva", "Multiplicação");
        TarefaDeMatematica matematica = new TarefaDeMatematica("Roberto Rodriguez", "Frações", "7.3", "8-19");
        TarefaDeRedacao redacao = new TarefaDeRedacao("Maria Antunes", "História da Europa", "As Causas da Segunda Guerra Mundial");

        Console.WriteLine(tarefa.ObterResumo());
        Console.WriteLine(matematica.ObterResumo());
        Console.WriteLine(matematica.ObterListaDeTarefas());
        Console.WriteLine(redacao.ObterResumo());
        Console.WriteLine(redacao.ObterInformacoesDaRedacao());
    }
}