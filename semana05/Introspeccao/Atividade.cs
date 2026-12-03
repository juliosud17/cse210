
using System;
using System.Collections.Generic;
using System.Threading;

public class Atividade
{
    private string _nome;
    private string _descricao;
    private int _duracao;
    private Random _random = new Random();

    public Atividade(string nome, string descricao)
    {
        _nome = nome;
        _descricao = descricao;
    }

    protected int ObterDuracao()
    {
        return _duracao;
    }

    protected void ExibirMensagemInicial()
    {
        Console.Clear();

        Console.WriteLine($"Bem-vindo à atividade de {_nome}.\n");
        Console.WriteLine($"{_descricao}\n");
        Console.WriteLine("Quantos segundos você deseja praticar?");

        bool valido = false;

        while (!valido || _duracao <= 0)
        {
            Console.Write("> ");
            string? resposta = Console.ReadLine();

            valido = int.TryParse(resposta, out _duracao);

            if (!valido || _duracao <= 0)
            {
                Console.WriteLine("Valor inválido. Tente novamente.");
            }
        }

        Console.Clear();
        Console.WriteLine("Prepare-se...");
        ExibirSpinner(5);
    }

    protected void ExibirMensagemFinal()
    {
        Console.WriteLine("\nParabéns, você fez um ótimo trabalho!");

        ExibirSpinner(3);

        Console.WriteLine($"Atividade concluída: {_nome} | Duração: {_duracao} segundos.");

        ExibirSpinner(3);
    }

    protected void ExibirSpinner(int segundos)
    {
        List<string> animacao = new List<string>
        {
            "|",
            "/",
            "-",
            "\\"
        };

        DateTime inicio = DateTime.Now;
        DateTime fim = inicio.AddSeconds(segundos);

        while (DateTime.Now < fim)
        {
            foreach (string caractere in animacao)
            {
                if (DateTime.Now >= fim)
                {
                    break;
                }

                Console.Write(caractere);
                Thread.Sleep(250);
                Console.Write("\b \b");
            }
        }
    }

    protected void ExibirContagemRegressiva(int segundos)
    {
        for (int i = segundos; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);

            for (int j = 0; j < i.ToString().Length; j++)
            {
                Console.Write("\b \b");
            }
        }
    }

    protected string SortearSemRepeticao(
        List<string> listaOriginal,
        List<string> listaDisponivel)
    {
        if (listaDisponivel.Count == 0)
        {
            listaDisponivel.AddRange(listaOriginal);
        }

        int indice = _random.Next(listaDisponivel.Count);

        string item = listaDisponivel[indice];

        listaDisponivel.RemoveAt(indice);

        return item;
    }

    protected int ObterTempoRestante(DateTime fim)
    {
        double restante = (fim - DateTime.Now).TotalSeconds;

        return Math.Max(0, (int)Math.Ceiling(restante));
    }
}
