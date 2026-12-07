// Criatividade: adicionei um sistema de niveis. A cada 500 pontos,
// o jogador sobe de nivel e recebe uma mensagem de comemoracao.
// Tambem adicionei validacao das entradas e bloqueio de pontos duplicados.
class Program
{
    static void Main(string[] args)
    {
        GerenciadorDeMetas gerenciador = new GerenciadorDeMetas();
        gerenciador.Iniciar();
    }
}
