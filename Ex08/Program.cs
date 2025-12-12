namespace Ex08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Funcionario funcionario = new Funcionario("Thiago", "Assistente", 2500);
            Gerente gerente = new Gerente("João", 4500);

            Console.WriteLine("Funcionário: " + funcionario.Nome);
            Console.WriteLine("Cargo: " + funcionario.Cargo);
            Console.WriteLine("Salário: " + funcionario.CalcularSalario());
            Console.WriteLine("-----------------------");
            Console.WriteLine("Gerente: " + gerente.Nome);
            Console.WriteLine("Cargo: " + gerente.Cargo);
            Console.WriteLine("Salário: " + gerente.CalcularSalario());
            Console.WriteLine();
            Console.WriteLine("Precione enter para sair");
            Console.ReadLine();
        }
    }
}
