using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    public class Usuario
    {
        public string Nome { get; set; }
        public int Idade { get; set; }
        public List<Emprestimo> Historico = new List<Emprestimo>();//= new List<Emprestimo>(); usado para inicializar a lista
        //public List<Emprestimo> Historico { get; set; } Substituido


        public Usuario(string nome, int idade)
        {
            Nome = nome;
            Idade = idade;
            Historico = new List<Emprestimo>();//Adicionada para para quando o ususario for criado já tenha lista
        }

        public void MostrarHistorico()
        {
            foreach (var e in Historico)
            {
                Console.WriteLine($"{e.LivroEmprestado.Titulo} - {e.DataEmprestimo.ToShortDateString()}");
            }
        }
    }
}


