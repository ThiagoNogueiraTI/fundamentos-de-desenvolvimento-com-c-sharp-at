namespace Ex10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            int numeroSorteado = random.Next(1, 51);
            Console.WriteLine("Adivinhe o número sorteado...(entre 1 e 50): ");
           for(int i = 1;  i <= 5; i++)
            {
                Console.WriteLine("Tentativa " + i + ": ");
                int palpite;
                try
                {
                    palpite = int.Parse(Console.ReadLine());
                }
                catch (Exception e)
                {
                    Console.WriteLine("Erro: digite somente número");
                    i--;
                    continue;

                }
                if(palpite <1 || palpite > 50)
                {
                    Console.WriteLine("Erro: digite valores entre 1 e 50");
                }
                else if(palpite == numeroSorteado)
                {
                    Console.WriteLine("Parabéns! Você acertou!");
                    Console.WriteLine("O número sorteado foi " + numeroSorteado);
                    break;
                }
                else if (i == 5)
                {
                    Console.WriteLine("Suas tentativas acabaram");
                    Console.WriteLine("O número sorteado foi: " + numeroSorteado);
                }
                else
                {
                    Console.WriteLine("Você errou!");
                }
            }
            Console.WriteLine();
            Console.WriteLine("Precione enter para sair");
            Console.ReadLine();
        }
    }
}
