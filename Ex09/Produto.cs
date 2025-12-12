using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex09
{
    internal class Produto
    {
        private string _nome;
        private int _qtdEmEstoque;
        private double _preco;

        public string Nome { get => _nome; set => _nome = value; }
        public double Preco { get => _preco; set => _preco = value; }
        public int QtdEmEstoque { get => _qtdEmEstoque; set => _qtdEmEstoque = value; }
    }
}
