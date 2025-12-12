using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex11
{
    internal class Arquivo
    {
        private string _nome;
        private StreamWriter _sw;
        private StreamReader _sr;
        public string Nome
        {
            get => _nome;
            set
            {
                if (!String.IsNullOrEmpty(value))
                {
                    _nome = value;
                }
            }
        }
        public Arquivo(string nome)
        {
            Nome = nome;
        }

        public void CriaAbreArquivo()
        {
            _sw = new StreamWriter("C:\\Arquivo\\" + Nome + ".txt", true);
        }

        public void FecharArquivo()
        {
            _sw.Close();
        }

        public void GravarContatos(Contato c)
        {
            string linha;
            linha = c.Nome + "," + c.Telefone + "," + c.Email;
            _sw.WriteLine(linha);
        }

        public List<Contato> LerContatos()
        {
            List<Contato> contatos = new List<Contato>();
            string caminho = "C:\\Arquivo\\" + Nome + ".txt";
            if (!File.Exists(caminho))
                return contatos;

            _sr = new StreamReader(caminho);
            string linha = _sr.ReadLine();
            while (linha != null)
            {
                string[] campos = linha.Split(',');
                Contato c = new Contato(campos[0], campos[1], campos[2]);
                contatos.Add(c);
                linha = _sr.ReadLine();
            }

            _sr.Close();
            return contatos;
        }
    }
}
