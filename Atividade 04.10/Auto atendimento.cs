using System;
using System.Globalization;
using System.Runtime.Intrinsics.Arm;

namespace alto_atendimento
{
    class Program
    {
        static void Main(string[] args)
        {
            double total = 0;

            const double precoHamburg = 15.50;
            const double precoBatataFrita = 10.00;
            const double precoRefrigerante = 8.00;
            const double precoSuco = 6.00;
            const string Sim = "sim";
            const string Nao = "não";

            Console.WriteLine("====== Bem Vindo ao chapados ======");

            Console.WriteLine("--- Cardápio ---");

            Console.WriteLine($"1. Hambúrguer (R$ {precoHamburg:F2})");
            Console.WriteLine($"2. Batata Frita (R$ {precoBatataFrita:F2})");
            Console.WriteLine($"3. Refrigerante (R$ {precoRefrigerante:F2})");
            Console.WriteLine($"4. Suco (R$ {precoSuco:F2})");
            Console.WriteLine("5. Finalizar o Pedido");
            Console.WriteLine("0. Sair");

            Console.WriteLine("-------------------------------------");
            Console.WriteLine("=====================================");

            while (true)
            {


                Console.WriteLine("Escolha uma das opções");
                string? entrada = Console.ReadLine();

                if (entrada == "0")
                {
                    Console.WriteLine("Obrigado e Volte Sempre!");
                    Environment.Exit(0);
                }
            
                else if (entrada == "1")
                {
                    total += precoHamburg;
                    Console.WriteLine("Você adicionou um hambúrguer");
                }
                else if (entrada == "2")
                {
                    total += precoBatataFrita;
                    Console.WriteLine("Você adicionou uma Batata Frita");

                    
                    Console.WriteLine("Deseja Adicionar mais alguma coisa? (sim/não)");
                    string resposta = Console.ReadLine();

                    // Verifica se a resposta é "não" ou "nao" para finalizar o pedido
                    if (resposta == "não" || resposta == "nao")
                    {
                        Console.WriteLine($"O total do seu pedido é R$ {total:F2}");
                        Console.WriteLine("Obrigado, volte sempre!");
                        break; 
                    }
                }
                else if (entrada == "3")
                {
                    total += precoRefrigerante;
                    Console.WriteLine("Você adicionou um Refrigerante");

                    Console.WriteLine("Deseja Adicionar mais alguma coisa? (sim/não)");
                    string resposta = Console.ReadLine();

                    if (resposta == "não" || resposta == "nao")
                    {
                        Console.WriteLine($"O total do seu pedido é R$ {total:F2}");
                        Console.WriteLine("Obrigado, volte sempre!");
                        break;
                    }

                }
                else if (entrada == "4")
                {
                    total += precoSuco;
                    Console.WriteLine("Você adicionou um Suco");

                    Console.WriteLine("Deseja Adicionar mais alguma coisa? (sim/não)");
                    string resposta = Console.ReadLine();

                    if (resposta == "não" || resposta == "nao")
                    {
                        Console.WriteLine($"O total do seu pedido é R$ {total:F2}");
                        Console.WriteLine("Obrigado, volte sempre!");
                        break;
                    }

                }
            
                else if (entrada == "5")
                {
                    Console.WriteLine($"O Total do seu pedido é R$ {total:F2}");
                    Console.WriteLine("Obrigado, Volte Sempre");
                    break;
                }
                else
                {
                    Console.WriteLine("Opção inválida, Digite uma das opções acima");
                }


            }
        }
    }
}