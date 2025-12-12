using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex08
{
    internal class Funcionario
    {
        public string Nome;
        public string Cargo;
        public double SalarioBase;

        public Funcionario(string nome, string cargo, double salarioBase)
        {
            Nome = nome;
            Cargo = cargo;
            SalarioBase = salarioBase;
        }

        public virtual double CalcularSalario()
        {
            return SalarioBase;
        }
    }
}
