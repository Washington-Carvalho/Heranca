using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empresa
{
    internal class Pessoa
    {
        public string nome;
        public string telefone;

        public void cadastrarNome()
        {
            Console.WriteLine("Digite seu nome:");
            this.nome = Console.ReadLine();
        }

        public void cadastrarTelefone()
        {
            Console.WriteLine("Digite seu telefone:");
            this.telefone = Console.ReadLine();
        }

        public void mostrarDados() 
        {
            Console.WriteLine("Nome:"+this.nome+"\nTelefone:"+this.telefone);
        }
    }
}
