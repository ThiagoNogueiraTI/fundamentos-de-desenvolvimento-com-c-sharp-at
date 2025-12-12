namespace Ex07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ContaBancaria contaBancaria = new ContaBancaria("João Silva");
            Console.WriteLine("Titular: " + contaBancaria.Titular);
            contaBancaria.Depositar(500.00);
            contaBancaria.ExibirSaldo();
            contaBancaria.sacar(700.00);
            contaBancaria.sacar(200.00);
            contaBancaria.ExibirSaldo();
            Console.WriteLine();
            Console.WriteLine("Precione enter para sair");
            Console.ReadLine();
        }
    }
}
