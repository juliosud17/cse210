
using System;
using System.Collections.Generic;

public class Reflexao : Atividade
{
    private List<string> _mensagens = new List<string>
    {
        "Pense em uma ocasião em que você defendeu outra pessoa.",
        "Pense em uma ocasião em que você fez algo realmente difícil.",
        "Pense em uma ocasião em que você ajudou alguém necessitado.",
        "Pense em uma ocasião em que você fez algo verdadeiramente altruísta."
    };

    private List<string> _perguntas = new List<string>
    {
        "Por que essa experiência foi significativa para você?",
        "Você já fez algo assim antes?",
        "Como você começou?",
        "Como você se sentiu quando terminou?",
        "O que tornou esse momento diferente de outras vezes em que você não teve tanto sucesso?",
        "Qual é a sua coisa favorita sobre essa experiência?",
        "O que você pode aprender com essa experiência que se aplica a outras situações?",
        "O que você aprendeu sobre si mesmo por meio dessa experiência?",
        "Como você pode manter essa experiência em mente no futuro?"
    };

    private List<string> _mensagensDisponiveis = new List<string>();
    private List<string> _perguntasDisponiveis = new List<string>();

    public Reflexao() : base(
        "Reflexão",
        "Esta atividade ajudará você a refletir sobre momentos da sua vida em que você demonstrou força e resiliência. Isso ajudará você a reconhecer o poder que você tem e como pode usá-lo em outros aspectos da sua vida.")
    {
    }

    public void Executar()
    {
        ExibirMensagemInicial();

        ExibirMensagem();

        ExibirPerguntas();

        ExibirMensagemFinal();
    }

    private string ObterMensagemAleatoria()
    {
        return SortearSemRepeticao(
            _mensagens, _mensagensDisponiveis);
    }

    private string ObterPerguntaAleatoria()
    {
        return SortearSemRepeticao(
            _perguntas, _perguntasDisponiveis);
    }

    private void ExibirMensagem()
    {
        Console.WriteLine("\nConsidere a seguinte mensagem:\n");

        Console.WriteLine($"--- {ObterMensagemAleatoria()} ---");

        Console.WriteLine("\nQuando estiver pronto, pressione Enter.");

        Console.ReadLine();

        Console.Write("\nReflita sobre as seguintes perguntas. Começando em: ");

        ExibirContagemRegressiva(5);

        Console.Clear();
    }

    private void ExibirPerguntas()
    {
        DateTime inicio = DateTime.Now;
        DateTime fim = inicio.AddSeconds(ObterDuracao());

        while (DateTime.Now < fim)
        {
            Console.Write($"> {ObterPerguntaAleatoria()} ");

            int tempoReflexao = Math.Min(
                10, ObterTempoRestante(fim));

            ExibirSpinner(tempoReflexao);

            Console.WriteLine();
        }
    }
}
