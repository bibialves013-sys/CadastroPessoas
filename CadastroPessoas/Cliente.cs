using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroPessoas
{
    public class Cliente : Pessoa
    {
        public string CodigoCliente { get; set; }
        public void ExibirDadosCliente()
        {
            Console.WriteLine("Código do cliente: " + CodigoCliente);
            Apresentar();
        }

        public Cliente(string nome, int idade, string codigoCliente)
            : base(nome, idade)
        {
            CodigoCliente = codigoCliente;
        }

        public override void Apresentar()
        {
            Console.WriteLine("Cliente: " + GetNome());
            Console.WriteLine("Idade: " + Idade);
            Console.WriteLine("NCódigo: " + CodigoCliente);
        }

    }
}
