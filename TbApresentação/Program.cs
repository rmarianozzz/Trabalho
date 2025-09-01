using System;
using Senai.TbApresentação.Modelos;
using Senai.TbApresentação.Service;
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var jogoService = new JogoService();

        int opcao;
        do
        {
            Console.Clear();
            Console.WriteLine("SISTEMA DE LOJA DE GAMES");
            Console.WriteLine("1 - Cadastrar Jogo");
            Console.WriteLine("2 - Listar Jogos");
            Console.WriteLine("3 - Registrar Compra");
            Console.WriteLine("4 - Relatório de Jogos Mais Vendidos");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opção: ");

            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Opção inválida! Pressione Enter para continuar...");
                Console.ReadLine();
                continue;
            }

            switch (opcao)
            {
                case 1:
                    CadastrarJogo(jogoService);
                    break;
                case 2:
                    ListarJogos(jogoService);
                    break;
                case 3:
                    Console.WriteLine("Registrar compra (em breve)...");
                    Console.ReadLine();
                    break;
                case 4:
                    Console.WriteLine("Relatório de jogos mais vendidos (em breve)...");
                    Console.ReadLine();
                    break;
                case 0:
                    Console.WriteLine("Saindo...");
                    break;
                default:
                    Console.WriteLine("Opção inválida!");
                    Console.ReadLine();
                    break;
            }

        } while (opcao != 0);
    }

    static void CadastrarJogo(JogoService jogoService)
    {
        Console.Clear();
        Console.WriteLine("CADASTRAR NOVO JOGO");

        Console.Write("Nome do jogo: ");
        string nome = Console.ReadLine();

        Console.Write("Preço do jogo (ex: 59,90): ");
        decimal preco;
        while (!decimal.TryParse(Console.ReadLine(), NumberStyles.Currency, CultureInfo.CurrentCulture, out preco))
        {
            Console.Write("Valor inválido! Digite novamente: ");
        }

        var jogo = new Jogo
        {
            Nome = nome,
            Preco = preco
        };

        jogoService.AdicionarJogo(jogo);
        Console.WriteLine("Jogo cadastrado com sucesso!");
        Console.WriteLine("Pressione Enter para continuar...");
        Console.ReadLine();
    }

    static void ListarJogos(JogoService jogoService)
    {
        Console.Clear();
        Console.WriteLine("LISTA DE JOGOS CADASTRADOS");
        var jogos = jogoService.ListarJogos();

        if (jogos.Count == 0)
        {
            Console.WriteLine("Nenhum jogo cadastrado.");
        }
        else
        {
            foreach (var jogo in jogos)
            {
                Console.WriteLine(jogo);
            }
        }

        Console.WriteLine("Pressione Enter para continuar...");
        Console.ReadLine();
    }
}
