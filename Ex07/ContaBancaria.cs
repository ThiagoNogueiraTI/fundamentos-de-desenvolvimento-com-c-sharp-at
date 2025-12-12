using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex07
{
    internal class ContaBancaria
    {
        public string Titular { get; set; }
        private double _saldo;

        public double Saldo { get => _saldo; set => _saldo = value; }


        public ContaBancaria(string titular)
        {
            Titular = titular;
            Saldo = 0;
        }

        public void Depositar(double valor)
        {
            if(valor <= 0)
            {
                Console.WriteLine("O valor do depósito deve ser positivo");
                return;
            }
            Saldo += valor;
            Console.WriteLine("Depósito de R$ " + valor.ToString("F2") + " realizado com sucesso!");
        }

        public void sacar(double valor)
        {
            if (Saldo >= valor)
            {
                Saldo -= valor;
                Console.WriteLine("Saque de R$ " + valor.ToString("F2") + " realizado com sucesso!");
            }
            else
            {
                Console.WriteLine("Tentativa de saque: R$ " + valor.ToString("F2"));
                Console.WriteLine("Saldo insuficiente para realizar o saque!");
            }
        }

        public void ExibirSaldo()
        {
            Console.WriteLine("Saldo atual: R$" + Saldo.ToString("F2"));
        }
    }
}
