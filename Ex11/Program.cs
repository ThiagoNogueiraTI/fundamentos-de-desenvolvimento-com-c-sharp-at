namespace Ex11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Contato> contatos = new List<Contato>();
            Arquivo a = new Arquivo("contatos");

            while (true)
            {
                Console.WriteLine("=== Gerenciador de Contatos ===");
                Console.WriteLine("1 - Adicionar novo contato");
                Console.WriteLine("2 - Listar contatos cadastrados");
                Console.WriteLine("3 - Sair");
                Console.Write("Escolha uma opção: ");
                int opcao = int.Parse(Console.ReadLine());
                if (opcao == 1)
                {
                    a.CriaAbreArquivo();
                    Contato c = new Contato();
                    Console.Write("Nome: ");
                    c.Nome = Console.ReadLine();
                    Console.Write("Telefone: ");
                    c.Telefone = Console.ReadLine();
                    Console.Write("Email: ");
                    c.Email = Console.ReadLine();
                    Console.WriteLine("Contato cadastrado com sucesso!");
                    a.GravarContatos(c);
                    a.FecharArquivo();
                }
                else if (opcao == 2)
                {
                    Console.WriteLine("Contatos cadastrados: ");
                    contatos = a.LerContatos();
                    foreach (Contato c in contatos)
                    {
                        Console.WriteLine("Nome: " + c.Nome + " | Telefone: " + c.Telefone + " | Email: " + c.Email);
                    }
                }
                else if (opcao == 3)
                {
                    Console.WriteLine("Encerrando programa...");
                    break;
                }
                else
                {
                    Console.WriteLine("Digite uma operação válida!");
                }
            }
            Console.WriteLine();
            Console.WriteLine("Precione enter para sair");
            Console.ReadLine();
        }
    }
}
