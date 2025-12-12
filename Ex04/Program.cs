namespace Ex04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Digite o dia de seu nascimento: ");
            int dia = int.Parse(Console.ReadLine());

            Console.Write("Digite o mês de seu nascimento: ");
            int mes = int.Parse(Console.ReadLine());

            Console.Write("Digite o ano de seu nascimento: ");
            int ano = int.Parse(Console.ReadLine());

            DateTime diaHoje = DateTime.Today;
            DateTime proximoAniversario = new DateTime(diaHoje.Year, mes, dia);

            if (proximoAniversario < diaHoje)
            {
                proximoAniversario = proximoAniversario.AddYears(1);
            }

            int diasFaltantes = (proximoAniversario - diaHoje).Days;
            if(diasFaltantes < 7)
            {
                Console.WriteLine("Aniversário em breve!!!!");
            }
            Console.WriteLine("Faltam " + diasFaltantes + " dias para o próximo aniversário");
            Console.WriteLine();
            Console.WriteLine("Precione enter para sair");
            Console.ReadLine();
        }
    }
}
