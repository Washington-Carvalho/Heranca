using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empresa
{
    internal class Funcinario:Pessoa
    {
        public double salario;

        public void cadastrarSalario() 
        {
            Console.WriteLine("Digite o salário do funcionário:");
            this.salario = Double.Parse(Console.ReadLine());
        }

        public void mostardadosFuncionario()
        {
            this.mostrarDados();
            this.mostrarSalario();
        }

        public void mostrarSalario() 
        {
            Console.WriteLine("Salario:"+ this.salario);    
        }
    }
    
}
