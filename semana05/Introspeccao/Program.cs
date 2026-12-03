
using System;

class Program
{
    static void Main(string[] args)
    {
        // Criatividade:
        // O programa registra quantas vezes cada atividade
        // foi realizada durante a execução.
        // Também evita repetir mensagens e perguntas
        // aleatórias até que todas tenham sido utilizadas.

        Respiracao respiracao = new Respiracao();
        Reflexao reflexao = new Reflexao();
        Listagem listagem = new Listagem();

        int totalRespiracao = 0;
        int totalReflexao = 0;
        int totalListagem = 0;

        string? opcao = "";

        while (opcao != "5")
        {
            Console.Clear();

            Console.WriteLine("Opções do menu:");
            Console.WriteLine("  1. Iniciar atividade de respiração");
            Console.WriteLine("  2. Iniciar atividade de reflexão");
            Console.WriteLine("  3. Iniciar atividade de listagem");
            Console.WriteLine("  4. Consultar estatísticas");
            Console.WriteLine("  5. Sair");

            Console.Write("Selecione uma opção: ");

            opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":

                    respiracao.Executar();
                    totalRespiracao++;

                    break;

                case "2":

                    reflexao.Executar();
                    totalReflexao++;

                    break;

                case "3":

                    listagem.Executar();
                    totalListagem++;

                    break;

                case "4":

                    Console.Clear();

                    Console.WriteLine("Estatísticas das atividades\n");

                    Console.WriteLine($"Respiração: {totalRespiracao}");
                    Console.WriteLine($"Reflexão: {totalReflexao}");
                    Console.WriteLine($"Listagem: {totalListagem}");

                    int total = totalRespiracao +
                                totalReflexao +
                                totalListagem;

                    Console.WriteLine($"\nTotal de atividades: {total}");

                    Console.WriteLine("\nPressione Enter para voltar.");

                    Console.ReadLine();

                    break;

                case "5":

                    Console.WriteLine("\nObrigado por utilizar nosso programa!");

                    break;

                default:

                    Console.WriteLine("\nOpção inválida. Tente novamente.");

                    Console.WriteLine("Pressione Enter para continuar.");

                    Console.ReadLine();

                    break;
            }
        }
    }
}
