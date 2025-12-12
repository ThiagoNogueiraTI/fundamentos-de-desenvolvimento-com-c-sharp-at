using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex08
{
    internal class Gerente : Funcionario
    {
        public Gerente(string nome, double salarioBase) : base(nome, "Gerente", salarioBase)
        {
        }

        public override double CalcularSalario()
        {
            return SalarioBase * 1.2;
        }
    }
}
