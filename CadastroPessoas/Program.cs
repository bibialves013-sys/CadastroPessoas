using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroPessoas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cliente clienteSemCodigo = new Cliente(
                "Bruno Lima", 
                31);


            Cliente cliente = new Cliente(
                "Ana Souza ",
                28,
                "CLI-001");

            cliente.Apresentar();
            cliente.Apresentar(true);

            Funcionario funcionario = new Funcionario(
                "Carlos Lima",
                35,
                4500.00m);

            Gerente gerente = new Gerente(
                "Marina Alves",
                42,
                7000.00m,
                "Tecnologia");

            Pessoa pessoaCliente = cliente;
            Pessoa pessoaFuncionario = funcionario;
            Pessoa pessoaGerente = gerente;

            pessoaCliente.Apresentar();
            pessoaFuncionario.Apresentar();
            pessoaGerente.Apresentar();

            Console.WriteLine("=== CLIENTE ===");
            cliente.ExibirDadosCliente();

            Console.WriteLine();
            Console.WriteLine("=== FUNCIONÁRIO ===");
            funcionario.ExibirDadosFuncionario();

            Console.WriteLine();
            Console.WriteLine("=== GERENTE ===");
            gerente.ExibirDadosGerente();

            Console.ReadKey();
        }

    }
}
