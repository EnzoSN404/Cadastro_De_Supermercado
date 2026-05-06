using System;
namespace centro_pokemon
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcao = 0;
            Console.BackgroundColor = ConsoleColor.Black;

            while (opcao != 5)
            {
                Console.Clear();

                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(@"

░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░  ██████╗░███████╗
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗  ██╔══██╗██╔════╝
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║  ██║░░██║█████╗░░
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║  ██║░░██║██╔══╝░░
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝  ██████╔╝███████╗
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░  ╚═════╝░╚══════╝

░██████╗██╗░░░██╗██████╗░███████╗██████╗░███╗░░░███╗███████╗██████╗░░█████╗░░█████╗░██████╗░░█████╗░
██╔════╝██║░░░██║██╔══██╗██╔════╝██╔══██╗████╗░████║██╔════╝██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔══██╗
╚█████╗░██║░░░██║██████╔╝█████╗░░██████╔╝██╔████╔██║█████╗░░██████╔╝██║░░╚═╝███████║██║░░██║██║░░██║
░╚═══██╗██║░░░██║██╔═══╝░██╔══╝░░██╔══██╗██║╚██╔╝██║██╔══╝░░██╔══██╗██║░░██╗██╔══██║██║░░██║██║░░██║
██████╔╝╚██████╔╝██║░░░░░███████╗██║░░██║██║░╚═╝░██║███████╗██║░░██║╚█████╔╝██║░░██║██████╔╝╚█████╔╝
╚═════╝░░╚═════╝░╚═╝░░░░░╚══════╝╚═╝░░╚═╝╚═╝░░░░░╚═╝╚══════╝╚═╝░░╚═╝░╚════╝░╚═╝░░╚═╝╚═════╝░░╚════╝░");

                Console.ResetColor();

                Console.WriteLine("\n Seja muito bem-vindo ao Mercadão Do Enzão Deixe Tudo Pro Patrão!!!");

                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("\n 1- Cadastrar Produto\n");
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("\n 2- Cadastrar Cliente\n");
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("\n 3- Cadastrar Funcionário\n");
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("\n 4- Cadastrar Fornecedor\n");
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                Console.WriteLine("\n 5- Sair\n");
                Console.ResetColor();

                Console.Write("\n Digite a opção escolhida: \n");

                int.TryParse(Console.ReadLine(), out opcao);

                switch (opcao)
                {
                    case 1:
                        cadastroProduto();
                        break;

                    case 2:
                        cadastroCliente();
                        break;

                    case 3:
                        cadastroFuncionario();
                        break;

                    case 4:
                        cadastroFornecedor();
                        break;

                    case 5:
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                        Console.WriteLine("Volte sempre!!! ");
                        System.Threading.Thread.Sleep(2000);
                        Console.ResetColor();
                        break;

                    default:
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        Console.WriteLine("Opção Invalída!!!\n");
                        Console.ResetColor();
                        System.Threading.Thread.Sleep(2000);
                        break;
                }
            }
        }
        static void cadastroProduto()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(@"
██████╗░██████╗░░█████╗░██████╗░██╗░░░██╗████████╗░█████╗░
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██║░░░██║╚══██╔══╝██╔══██╗
██████╔╝██████╔╝██║░░██║██║░░██║██║░░░██║░░░██║░░░██║░░██║
██╔═══╝░██╔══██╗██║░░██║██║░░██║██║░░░██║░░░██║░░░██║░░██║
██║░░░░░██║░░██║╚█████╔╝██████╔╝╚██████╔╝░░░██║░░░╚█████╔╝
╚═╝░░░░░╚═╝░░╚═╝░╚════╝░╚═════╝░░╚═════╝░░░░╚═╝░░░░╚════╝░");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n Digite o Nome do Produto:");
            string nome = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n Digite o Preço do Produto:");
            double preco = double.Parse(Console.ReadLine());

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\n Digite a Validade:");
            string validade = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine("\n Digite o Peso Aproximado:");
            double peso = double.Parse(Console.ReadLine());

            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("\nProduto Cadastrado com Sucesso!!!");
            System.Threading.Thread.Sleep(3000);
            Console.ResetColor();
        }
        static void cadastroCliente()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(@"
░█████╗░██╗░░░░░██╗███████╗███╗░░██╗████████╗███████╗
██╔══██╗██║░░░░░██║██╔════╝████╗░██║╚══██╔══╝██╔════╝
██║░░╚═╝██║░░░░░██║█████╗░░██╔██╗██║░░░██║░░░█████╗░░
██║░░██╗██║░░░░░██║██╔══╝░░██║╚████║░░░██║░░░██╔══╝░░
╚█████╔╝███████╗██║███████╗██║░╚███║░░░██║░░░███████╗
░╚════╝░╚══════╝╚═╝╚══════╝╚═╝░░╚══╝░░░╚═╝░░░╚══════╝");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n Nome:");
            string nome = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n Telefone: ");
            string telefone = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\n CEP: ");
            string cep = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("\nCliente Cadastrado!!! ");
            System.Threading.Thread.Sleep(3000);
            Console.ResetColor();
        }
        static void cadastroFuncionario()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(@"
███████╗██╗░░░██╗███╗░░██╗░█████╗░██╗░█████╗░███╗░░██╗░█████╗░██████╗░██╗░█████╗░░██████╗
██╔════╝██║░░░██║████╗░██║██╔══██╗██║██╔══██╗████╗░██║██╔══██╗██╔══██╗██║██╔══██╗██╔════╝
█████╗░░██║░░░██║██╔██╗██║██║░░╚═╝██║██║░░██║██╔██╗██║███████║██████╔╝██║██║░░██║╚█████╗░
██╔══╝░░██║░░░██║██║╚████║██║░░██╗██║██║░░██║██║╚████║██╔══██║██╔══██╗██║██║░░██║░╚═══██╗
██║░░░░░╚██████╔╝██║░╚███║╚█████╔╝██║╚█████╔╝██║░╚███║██║░░██║██║░░██║██║╚█████╔╝██████╔╝
╚═╝░░░░░░╚═════╝░╚═╝░░╚══╝░╚════╝░╚═╝░╚════╝░╚═╝░░╚══╝╚═╝░░╚═╝╚═╝░░╚═╝╚═╝░╚════╝░╚═════╝░");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n Nome: ");
            string nome = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n Telefone: ");
            string telefone = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\n CEP: ");
            string cep = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n Cargo: ");
            string cargo = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("\n Salário: ");
            double salario = double.Parse(Console.ReadLine());

            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("\nFuncionário cadastrado!!! ");
            System.Threading.Thread.Sleep(3000);
            Console.ResetColor();
        }

        static void cadastroFornecedor()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(@"
███████╗░█████╗░██████╗░███╗░░██╗███████╗░█████╗░███████╗██████╗░░█████╗░██████╗░
██╔════╝██╔══██╗██╔══██╗████╗░██║██╔════╝██╔══██╗██╔════╝██╔══██╗██╔══██╗██╔══██╗
█████╗░░██║░░██║██████╔╝██╔██╗██║█████╗░░██║░░╚═╝█████╗░░██║░░██║██║░░██║██████╔╝
██╔══╝░░██║░░██║██╔══██╗██║╚████║██╔══╝░░██║░░██╗██╔══╝░░██║░░██║██║░░██║██╔══██╗
██║░░░░░╚█████╔╝██║░░██║██║░╚███║███████╗╚█████╔╝███████╗██████╔╝╚█████╔╝██║░░██║
╚═╝░░░░░░╚════╝░╚═╝░░╚═╝╚═╝░░╚══╝╚══════╝░╚════╝░╚══════╝╚═════╝░░╚════╝░╚═╝░░╚═╝");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n Nome: ");
            string nome = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n CNPJ: ");
            string cnpj = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\n O que fornece: ");
            string fornece = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("\nFornecedor cadastrado!!! ");
            System.Threading.Thread.Sleep(3000);
            Console.ResetColor();
        }
    }
}