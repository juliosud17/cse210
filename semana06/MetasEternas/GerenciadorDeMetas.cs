using System;
using System.Collections.Generic;
using System.IO;

public class GerenciadorDeMetas
{
    private List<Meta> _metas = new List<Meta>();
    private int _pontos;

    public GerenciadorDeMetas() { }

    public void Iniciar()
    {
        while (true)
        {
            ExibirInfoJogador();
            Console.WriteLine("1. Criar meta\n2. Listar metas\n3. Salvar metas\n4. Carregar metas\n5. Registrar evento\n6. Sair");
            Console.Write("Escolha uma opcao: ");
            switch (Console.ReadLine())
            {
                case "1": CriarMeta(); break;
                case "2": ListarDetalhesDasMetas(); break;
                case "3": SalvarMetas(); break;
                case "4": CarregarMetas(); break;
                case "5": RegistrarEvento(); break;
                case "6": return;
                case null: return;
                default: Console.WriteLine("Opcao invalida."); break;
            }
        }
    }

    public void ExibirInfoJogador()
    {
        Console.WriteLine($"\nVoce tem {_pontos} pontos. Nivel: {_pontos / 500 + 1}");
        Console.WriteLine($"Faltam {500 - _pontos % 500} pontos para o proximo nivel.\n");
    }

    public void ListarNomesDasMetas()
    {
        for (int i = 0; i < _metas.Count; i++)
            Console.WriteLine($"{i + 1}. {_metas[i].ObterNome()}");
    }

    public void ListarDetalhesDasMetas()
    {
        if (_metas.Count == 0) Console.WriteLine("Nenhuma meta cadastrada.");
        for (int i = 0; i < _metas.Count; i++)
            Console.WriteLine($"{i + 1}. {_metas[i].ObterDetalhesEmTexto()}");
    }

    public void CriarMeta()
    {
        Console.WriteLine("1. Meta simples\n2. Meta eterna\n3. Meta de lista de tarefas");
        int tipo = LerNumero("Tipo: ", 1, 3);
        string nome = LerTexto("Nome: ");
        string descricao = LerTexto("Descricao: ");
        int pontos = LerNumero("Pontos por evento: ", 1, 1000000);
        switch (tipo)
        {
            case 1: _metas.Add(new MetaSimples(nome, descricao, pontos)); break;
            case 2: _metas.Add(new MetaEterna(nome, descricao, pontos)); break;
            case 3:
                int total = LerNumero("Quantidade de vezes: ", 1, int.MaxValue);
                int bonus = LerNumero("Bonus: ", 0, 1000000);
                _metas.Add(new MetaDeListaDeTarefas(nome, descricao, pontos, total, bonus));
                break;
        }
        Console.WriteLine("Meta criada!");
    }

    public void RegistrarEvento()
    {
        if (_metas.Count == 0)
        {
            Console.WriteLine("Nenhuma meta cadastrada.");
            return;
        }
        ListarNomesDasMetas();
        int indice = LerNumero("Qual meta voce realizou? ", 1, _metas.Count) - 1;
        Meta meta = _metas[indice];
        if (meta.EstaConcluida())
        {
            Console.WriteLine("Essa meta ja foi concluida.");
            return;
        }
        int nivelAnterior = _pontos / 500 + 1;
        int ganhos = meta.RegistrarEvento();
        _pontos += ganhos;
        Console.WriteLine($"Parabens! Voce ganhou {ganhos} pontos.");
        int novoNivel = _pontos / 500 + 1;
        if (novoNivel > nivelAnterior)
            Console.WriteLine($"Parabens! Voce chegou ao nivel {novoNivel}!");
    }

    public void SalvarMetas()
    {
        Console.Write("Nome do arquivo: ");
        string arquivo = Console.ReadLine() ?? "";
        try
        {
            using (StreamWriter escritor = new StreamWriter(arquivo))
            {
                escritor.WriteLine(_pontos);
                foreach (Meta meta in _metas)
                    escritor.WriteLine(meta.ObterRepresentacaoEmTexto());
            }
            Console.WriteLine("Metas salvas!");
        }
        catch (Exception erro) { Console.WriteLine($"Erro ao salvar: {erro.Message}"); }
    }

    public void CarregarMetas()
    {
        Console.Write("Nome do arquivo: ");
        string arquivo = Console.ReadLine() ?? "";
        try
        {
            string[] linhas = File.ReadAllLines(arquivo);
            int pontos = int.Parse(linhas[0]);
            List<Meta> metasCarregadas = new List<Meta>();
            for (int i = 1; i < linhas.Length; i++)
            {
                string[] partes = linhas[i].Split('|');
                string nome = partes[1];
                string descricao = partes[2];
                int valor = int.Parse(partes[3]);
                switch (partes[0])
                {
                    case "MetaSimples":
                        metasCarregadas.Add(new MetaSimples(nome, descricao, valor, bool.Parse(partes[4]))); break;
                    case "MetaEterna":
                        metasCarregadas.Add(new MetaEterna(nome, descricao, valor)); break;
                    case "MetaDeListaDeTarefas":
                        metasCarregadas.Add(new MetaDeListaDeTarefas(nome, descricao, valor, int.Parse(partes[4]), int.Parse(partes[5]), int.Parse(partes[6]))); break;
                    default: throw new FormatException("Tipo de meta desconhecido.");
                }
            }
            _pontos = pontos;
            _metas = metasCarregadas;
            Console.WriteLine("Metas carregadas!");
        }
        catch (Exception erro) { Console.WriteLine($"Erro ao carregar: {erro.Message}"); }
    }

    private int LerNumero(string mensagem, int minimo, int maximo)
    {
        while (true)
        {
            Console.Write(mensagem);
            if (int.TryParse(Console.ReadLine(), out int numero) && numero >= minimo && numero <= maximo)
                return numero;
            Console.WriteLine("Digite um numero valido.");
        }
    }

    private string LerTexto(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            string texto = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(texto) && !texto.Contains("|")) return texto;
            Console.WriteLine("Digite um texto nao vazio e sem o caractere |.");
        }
    }
}
