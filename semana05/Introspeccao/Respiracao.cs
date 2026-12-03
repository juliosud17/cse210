
using System;

public class Respiracao : Atividade
{
    public Respiracao() : base(
        "Respiração",
        "Esta atividade ajudará você a relaxar, inspirando e expirando lentamente. Limpe sua mente e concentre-se na sua respiração.")
    {
    }

    public void Executar()
    {
        ExibirMensagemInicial();

        DateTime inicio = DateTime.Now;
        DateTime fim = inicio.AddSeconds(ObterDuracao());

        while (DateTime.Now < fim)
        {
            Console.Write("\nInspire... ");

            int tempoInspiracao = Math.Min(
                4, ObterTempoRestante(fim));

            ExibirContagemRegressiva(tempoInspiracao);

            if (DateTime.Now >= fim)
            {
                break;
            }

            Console.Write("\nExpire... ");

            int tempoExpiracao = Math.Min(
                6, ObterTempoRestante(fim));

            ExibirContagemRegressiva(tempoExpiracao);

            Console.WriteLine();
        }

        Console.WriteLine();

        ExibirMensagemFinal();
    }
}
