using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex06
{
    internal class Aluno
    {
        private string _nome;
        private string _matricula;
        private string _curso;
        private double _mediaDasNotas;

        public string Nome { get => _nome; set => _nome = value; }
        public string Matricula { get => _matricula; set => _matricula = value; }
        public string Curso { get => _curso; set => _curso = value; }
        public double MediaDasNotas { get => _mediaDasNotas; set => _mediaDasNotas = value; }

        public Aluno(string nome, string matricula, string curso, double mediaDasNotas)
        {
            Nome = nome;
            Matricula = matricula;
            Curso = curso;
            MediaDasNotas = mediaDasNotas;
        }

        public void ExibirDados()
        {
            Console.WriteLine("Nome: " + _nome);
            Console.WriteLine("Matrícula: " + _matricula);
            Console.WriteLine("Curso: " + _curso);
            Console.WriteLine("Média das Notas: " + _mediaDasNotas);
            Console.WriteLine("Status: " + VerificarAprovacao());
        }

        public string VerificarAprovacao()
        {
            if(MediaDasNotas >= 7)
            {
                return "Aprovado";
            }else
            {
                return "Reprovado";
            }
        }
    }
}
