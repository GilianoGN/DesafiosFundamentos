using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DesafioFundamentos.Models
{
    public class Estacionamento
    {
        private decimal precoInicial = 0;
        private decimal precoPorHora = 0;
        private decimal precoLimpeza = 0;
        private List<string> veiculos = new List<string>();
        private List<string> limparVeiculo = new List<string>();

        public Estacionamento(decimal precoInicial, decimal precoPorHora, decimal precoLimpeza)
        {
            this.precoInicial = precoInicial;
            this.precoPorHora = precoPorHora;
            this.precoLimpeza = precoLimpeza;
        }

        public void AdicionarVeiculo()
        {
            string placa = "";
            do
            {
                Console.WriteLine("Digite a placa do veículo para estacionar (Ou vazio para sair):");
                placa = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(placa))
                {
                    break;
                }
                else if (placa.Length != 7)
                {
                    Console.WriteLine("Placa inválida. A placa deve conter exatamente 7 caracteres. Tente novamente.");
                    continue;
                }
                else if (veiculos.Any(x => x.ToUpper() == placa.ToUpper()))
                {
                    Console.WriteLine("Veículo já está estacionado. Tente novamente.");
                    continue;
                }
                else
                {
                    veiculos.Add(placa);
                    Console.WriteLine($"Veículo com a placa {placa} foi adicionado.");
                    break;
                }
            } while (true);
        }

        public void RemoverVeiculo()
        {
            if (veiculos.Count == 0)
            {
                Console.WriteLine("Não há veículos para remover.");
                return;
            }
            ListarVeiculos();
            Console.WriteLine("Digite a placa do veículo para remover:");
            string placa = Console.ReadLine();

            if (veiculos.Any(x => x.ToUpper() == placa.ToUpper()))
            {
                int limpeza = 0;
                if (limparVeiculo.Any(x => x.ToUpper() == placa.ToUpper()))
                {
                    limparVeiculo.Remove(placa);
                    limpeza = 1;
                }
                Console.WriteLine("Digite a quantidade de horas que o veículo permaneceu estacionado:");
                int horas = Convert.ToInt32(Console.ReadLine());

                decimal valorTotal = precoInicial + (precoPorHora * horas) + (precoLimpeza * limpeza);
                veiculos.Remove(placa);

                Console.WriteLine($"O veículo {placa} foi removido e o preço total foi de: R$ {valorTotal}");
            }
            else
            {
                Console.WriteLine("Desculpe, esse veículo não está estacionado aqui. Confira se digitou a placa corretamente.");
            }
        }

        public void LimparVeiculo()
        {
            if (veiculos.Count == 0)
            {
                Console.WriteLine("Não há veículos para limpar.");
                return;
            }
            ListarVeiculos();
            Console.WriteLine("Digite a placa do veículo para limpar:");
            string placa = Console.ReadLine();

            if (veiculos.Any(x => x.ToUpper() == placa.ToUpper()))
            {
                limparVeiculo.Add(placa);
                Console.WriteLine($"O veículo {placa} foi limpo.");
            }
            else
            {
                Console.WriteLine("Desculpe, esse veículo não está estacionado aqui. Confira se digitou a placa corretamente.");
            }
        }


        public void ListarVeiculos()
        {
            if (veiculos.Any())
            {
                int contador = 1;
                Console.WriteLine("Os veículos estacionados são:");
                foreach (string placa in veiculos)
                {
                    Console.Write(placa);
                    if (contador % 5 == 0)
                    {
                        Console.WriteLine("");
                    }
                    else
                    {
                        if (contador != veiculos.Count)
                        {
                            Console.Write(" | ");
                        }
                    }
                    contador++;
                }
            }
            else
            {
                Console.WriteLine("Não há veículos estacionados.");
            }
            Console.WriteLine("");
        }
    }
}