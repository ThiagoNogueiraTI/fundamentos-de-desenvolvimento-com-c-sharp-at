namespace Ex09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Produto> produtos = new List<Produto>();
            while (true)
            {
                Console.WriteLine("Cadastro de produtos:");
                Console.WriteLine("1 - Inserir produto");
                Console.WriteLine("2 - Listar produtos");
                Console.WriteLine("3 - Para sair");
                int opcao = int.Parse(Console.ReadLine());
                if (opcao == 1)
                {
                    if(produtos.Count == 5)
                    {
                        Console.WriteLine("Limite de produtos atingido!");
                    } else
                    {
                        Produto produto = new Produto();
                        Console.WriteLine("Digite o nome do produto: ");
                        produto.Nome = Console.ReadLine();
                        Console.WriteLine("Digite a quantidade em estoque: ");
                        produto.QtdEmEstoque = int.Parse(Console.ReadLine());
                        Console.WriteLine("Digite o preço unitário: ");
                        produto.Preco = double.Parse(Console.ReadLine());
                        produtos.Add(produto);
                        try
                        {
                            StreamWriter sw = File.AppendText("C:\\Arquivo\\estoque.txt");
                            sw.WriteLine(produto.Nome + "," + produto.QtdEmEstoque + "," + produto.Preco);
                            sw.Close();
                        }
                        catch (DirectoryNotFoundException e)
                        {
                            Console.WriteLine("Diretório não encontrado. Erro: " + e.Message);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine("Erro: " + e.Message);
                        }
                    }     
                }
                else if (opcao == 2)
                {
                    foreach (Produto p in produtos)
                    {
                        Console.WriteLine("Produto: " + p.Nome + " | Quantidade: " + p.QtdEmEstoque + " | Preço: R$ " + p.Preco.ToString("F2"));
                    }
                    String linha;
                    Console.WriteLine("Mostrando do arquivo");
                    try
                    {
                        StreamReader sr = new StreamReader("C:\\Arquivo\\estoque.txt");
                        linha = sr.ReadLine();
                        while (linha != null)
                        {
                            Console.WriteLine(linha);
                            linha = sr.ReadLine();
                        }
                        sr.Close();
                    }
                    catch (DirectoryNotFoundException e)
                    {
                        Console.WriteLine("Erro, diretório não encontrado. Erro: " + e.Message);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Erro: " + e.Message);
                    }
                }
                else if (opcao == 3)
                {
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
