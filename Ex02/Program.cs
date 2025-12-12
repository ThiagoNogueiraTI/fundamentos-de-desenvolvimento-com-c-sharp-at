namespace Ex02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Digite seu nome completo: ");
            string nome = Console.ReadLine();
            Console.WriteLine("Entrada: " + nome);
            char[] nomeArray = new char[nome.Length];
            for (int i = 0; i < nome.Length; i++)
            {
                nomeArray[i] = nome[i];
            }
            Console.Write("Saída: ");
            char[] alfabeto = "abcdefghijklmnopqrstuvwxyzab".ToCharArray();
            for (int i = 0; i < nomeArray.Length; i++)
            {
                if (nomeArray[i] == ' ')
                {
                    Console.Write(' ');
                } else
                {
                    bool maiuscula = char.IsUpper(nomeArray[i]);
                    char letraMinuscula = char.ToLower(nomeArray[i]);
                    for (int j = 0; j < 26; j++)
                    {
                        if (alfabeto[j] == letraMinuscula)
                        {
                            Console.Write(maiuscula ? char.ToUpper(alfabeto[j + 2]) : alfabeto[j + 2]);
                            break;
                        }
                    }
                }
            }
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("Precione enter para sair");
            Console.ReadLine();
        }
    }
}
