using DesafioFundamentos.Models;

Console.OutputEncoding = System.Text.Encoding.UTF8;

decimal precoInicial = 0;
decimal precoPorHora = 0;
decimal precoLimpeza = 0;

Console.Clear();
Console.WriteLine("Seja bem-vindo ao sistema de estacionamento!\n" + "Digite o preço inicial:");
precoInicial = Convert.ToDecimal(Console.ReadLine());
Console.WriteLine("Digite o preço por hora:");
precoPorHora = Convert.ToDecimal(Console.ReadLine());
Console.WriteLine("Digite o preço da limpeza de veiculos:");
precoLimpeza = Convert.ToDecimal(Console.ReadLine());

Estacionamento es = new Estacionamento(precoInicial, precoPorHora, precoLimpeza);

string opcao = string.Empty;
bool exibirMenu = true;

while (exibirMenu)
{
    Console.Clear();
    Console.WriteLine("========================================");
    Console.WriteLine("         ESTACIONAMENTO CAPIVARA        ");
    Console.WriteLine("========================================");
    Console.WriteLine("1 - CADASTRAR VEÍCULO");
    Console.WriteLine("2 - REMOVER VEÍCULO");
    Console.WriteLine("3 - LIMPAR VEÍCULO");
    Console.WriteLine("4 - LISTAR VEÍCULOS");
    Console.WriteLine("5 - ENCERRAR");
    Console.WriteLine("========================================");
    Console.Write("DIGITE A SUA OPÇÃO: ");
    opcao = Console.ReadLine();

    switch (opcao)
    {
        case "1":
            es.AdicionarVeiculo();
            break;
        case "2":
            es.RemoverVeiculo();
            break;
        case "3":
            es.LimparVeiculo();
            break;
        case "4":
            es.ListarVeiculos();
            break;
        case "5":
            exibirMenu = false;
            break;
        default:
            Console.WriteLine("Opção inválida, tente novamente.");
            break;
    }

    Console.WriteLine("Pressione uma tecla para continuar...");
    Console.ReadLine();
}

Console.WriteLine("O programa se encerrou.");