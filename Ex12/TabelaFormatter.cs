using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex12
{
    internal class TabelaFormatter : ContatoFormatter
    {
        public override void ExibirContatos(List<Contato> contatos)
        {
            Console.WriteLine("--------------------------------------");
            Console.WriteLine("| Nome | Telefone | Email |");
            Console.WriteLine("--------------------------------------");
            foreach (Contato c in contatos)
            {
                Console.WriteLine("| " + c.Nome + " | " + c.Telefone + " | " + c.Email + " |");
            }
            Console.WriteLine("--------------------------------------");
        }
    }
}
