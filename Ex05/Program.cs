using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Ex05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DateTime dataFormatura = new DateTime(2026, 12, 15);
            Console.Write("Digite a data atual (dd/MM/yyyy): ");
            DateTime dataAtual;
            while (!DateTime.TryParse(Console.ReadLine(), out dataAtual))
            {
                Console.Write("Data inválida, digite novamente: ");
            }

            if(dataAtual > DateTime.Today)
            {
                Console.WriteLine("Erro: a data atual informada não pode ser no futuro!");
                Console.WriteLine();
                Console.WriteLine("Precione enter para sair");
                Console.ReadLine();
                return;
            }
            if(dataAtual > dataFormatura)
            {
                Console.WriteLine("Parabéns! Você já deveria estar formado!");
                Console.WriteLine();
                Console.WriteLine("Precione enter para sair");
                Console.ReadLine();
                return;
            }
            int anos = dataFormatura.Year - dataAtual.Year;
            int meses = dataFormatura.Month - dataAtual.Month;
            int dias = dataFormatura.Day - dataAtual.Day;

            if (dias < 0)
            {
                meses -= 1;
                dias += DateTime.DaysInMonth(dataAtual.Year, dataAtual.Month);
            }

            if (meses < 0)
            {
                anos -= 1;
                meses += 12;
            }
            if(meses < 6 && anos == 0)
            {
                Console.WriteLine("Faltam " + meses + " meses e " + dias + " dias para sua formatura!");
                Console.WriteLine("A reta final chegou! Prepare-se para a formatura!");
            }
            else
            {
                {
                    Console.WriteLine("Faltam " + anos + " anos, " + meses + " meses e " + dias + " dias para sua formatura!");
                }
            }
            Console.WriteLine();
            Console.WriteLine("Precione enter para sair");
            Console.ReadLine();
        }
    }
}
