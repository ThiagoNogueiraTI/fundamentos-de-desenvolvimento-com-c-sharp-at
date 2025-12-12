namespace Ex06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Aluno aluno = new Aluno("Thiago", "25487861", "Análise e desenvolvimento de sistemas", 8.6);

            aluno.ExibirDados();
            Console.WriteLine();
            Console.WriteLine("Precione enter para sair");
            Console.ReadLine();
        }
    }
}
