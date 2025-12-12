namespace Ex03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Digite o primeiro número: ");
            double numero1;
            while(!double.TryParse(Console.ReadLine(), out numero1))
            {
                Console.WriteLine("Número inválido. Tente novamente...");
                Console.Write("Digite o primeiro número: ");
            }
            Console.Write("Digite o segundo número: ");
            double numero2;
            while (!double.TryParse(Console.ReadLine(), out numero2))
            {
                Console.WriteLine("Número inválido. Tente novamente...");
                Console.Write("Digite o segundo número: ");
            }
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("Digite 1 para Soma");
            Console.WriteLine("Digite 2 para Subtração");
            Console.WriteLine("Digite 3 para Multiplicação");
            Console.WriteLine("Digite 4 para Divisão");
            Console.WriteLine("-----------------------------------");
            Console.Write("Escolha a operação matemática: ");
            int opcao = int.Parse(Console.ReadLine());
            if (opcao == 1)
            {
                Console.WriteLine("Resultado: " + (numero1 + numero2));
            }
            else if (opcao == 2)
            {
                Console.WriteLine("Resultado: " + (numero1 - numero2));
            }
            else if (opcao == 3)
            {
                Console.WriteLine("Resultado: " + (numero1 * numero2));
            }
            else if (opcao == 4)
            {
                if(numero2 == 0)
                {
                    Console.WriteLine("Impossível divisão por zero");
                    Console.WriteLine();
                    Console.WriteLine("Precione enter para sair");
                    Console.ReadLine();
                    return;
                }
                Console.WriteLine("Resultado: " + (numero1 / numero2));
            }
            else
            {
                Console.WriteLine("Opção inválida");
            }
            Console.WriteLine();
            Console.WriteLine("Precione enter para sair");
            Console.ReadLine();
        }
    }
}
