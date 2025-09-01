using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    public class Biblioteca
    {
        private List<Livro> catalogo;

        public List<Emprestimo> Emprestimos = new List<Emprestimo>();//inicializa uma lista

        //     public List<Emprestimo> Emprestimos { get; set; } substituido

        private List<Usuario> usuarios = new List<Usuario>();//inicializa uma lista

        //     private List<Usuario> usuarios;substituido

        private List<Funcionario> funcionarios = new List<Funcionario>();//inicializa uma lista

        //     private List<Funcionario> funcionarios;substituido
            
        private object funcionario;

    
        public Biblioteca()
        {
            catalogo = new List<Livro>();
        }

        public void AdicionarLivro(Livro livro)
        {
            catalogo.Add(livro);   //catalogo.Addd(livro); retirada de um d
        }

        public void RegistrarUsuario(Usuario u)
        {
            usuarios.Add(u);
        }

        public void ContratarFuncionario(Funcionario f)
        {
            funcionarios.Add(f);    //funcionario.Add(f); Adicionado um s
        }

        public void MostrarCatalogo()
        {
            foreach (var l in catalogo)
            {
                l.MostrarInformacoes();
            }
        }
    }
}



