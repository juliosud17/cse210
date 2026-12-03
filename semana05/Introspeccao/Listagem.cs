
using System;
using System.Collections.Generic;
using System.Threading;

public class Listagem : Atividade
{
    private int _contador;

    private List<string> _mensagens = new List<string>
    {
        "Quem são as pessoas que você aprecia?",
        "Quais são seus pontos fortes pessoais?",
        "Quem são as pessoas que você ajudou esta semana?",
        "Quando você sentiu o Espírito Santo neste mês?",
        "Quem são alguns dos seus heróis pessoais?"
    };

    private List<string> _mensagensDisponiveis = new List<string>();

    public Listagem() : base(
        "Listagem",
        "Esta atividade ajudará você a refletir sobre as coisas boas da sua vida, fazendo com que você liste o máximo de coisas que puder em uma determinada área.")
    {
    }

    public void Executar()
    {
        ExibirMensagemInicial();

        Console.WriteLine("\nListe o máximo de itens que conseguir:");

        Console.WriteLine($"\n--- {ObterMensagemAleatoria()} ---");

        Console.Write("\nVocê pode começar em: ");

        ExibirContagemRegressiva(5);

        Console.WriteLine("\n");

        List<string> itens = ObterItensUsuario();

        _contador = itens.Count;

        Console.WriteLine($"\nVocê listou {_contador} itens!");

        ExibirMensagemFinal();
    }

    private string ObterMensagemAleatoria()
    {
        return SortearSemRepeticao(
            _mensagens, _mensagensDisponiveis);
    }

    private List<string> ObterItensUsuario()
    {
        List<string> itens = new List<string>();

        string item = "";

        DateTime inicio = DateTime.Now;
        DateTime fim = inicio.AddSeconds(ObterDuracao());

        Console.Write("> ");

        while (DateTime.Now < fim)
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo tecla = Console.ReadKey(true);

                if (tecla.Key == ConsoleKey.Enter)
                {
                    if (!string.IsNullOrWhiteSpace(item))
                    {
                        itens.Add(item.Trim());
                    }

                    item = "";

                    Console.WriteLine();
                    Console.Write("> ");
                }
                else if (tecla.Key == ConsoleKey.Backspace)
                {
                    if (item.Length > 0)
                    {
                        item = item.Remove(item.Length - 1);

                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(tecla.KeyChar))
                {
                    item += tecla.KeyChar;

                    Console.Write(tecla.KeyChar);
                }
            }
            else
            {
                Thread.Sleep(50);
            }
        }

        Console.WriteLine();

        return itens;
    }
}
