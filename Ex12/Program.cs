namespace Ex12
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
                    ContatoFormatter f;
                    contatos = a.LerContatos();
                    Console.WriteLine("Escolha o formato de visualização dos dados:");
                    Console.WriteLine("1 - Markdown");
                    Console.WriteLine("2 - Tabela");
                    Console.WriteLine("3 - Texto puro");
                    int formato = int.Parse(Console.ReadLine());
                    if (formato == 1)
                    {
                        f = new MarkdownFormatter();
                        f.ExibirContatos(contatos);
                    }
                    else if (formato == 2)
                    {
                        f = new TabelaFormatter();
                        f.ExibirContatos(contatos);
                    } else if(formato == 3)
                    {
                        f = new RawTextFormatter();
                        f.ExibirContatos(contatos);
                    } else
                    {
                        Console.WriteLine("Opção inválida");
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
        }
    }
}
