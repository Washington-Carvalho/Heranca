using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empresa
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Funcinario novoFuncionario = new Funcinario();
            novoFuncionario.cadastrarNome();
            novoFuncionario.cadastrarTelefone();
            novoFuncionario.cadastrarSalario();
            Console.WriteLine("\n = = =  - - -  = = =");
            novoFuncionario.mostardadosFuncionario();
        }
    }
}
