using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroPessoas
{
    public abstract class Pessoa
    {
        private string nome;
        private int idade;

        public int Idade
        {
            get
            {
                return idade;
            }
            set 
            {
                if (value >= 0)
                {
                    idade= value;
                }
            }
        }

        public Pessoa(string nome, int idade)
        {
            SetNome(nome); 
            SetIdade(idade);
        }

        public string GetNome() 
        { 
            return nome;
        }

        public void  SetNome(string novoNome)
        {
            nome= novoNome;
        }

        public int GetIdade() 
          
        { 
            return idade;
        }
        
         
        public void SetIdade(int novaIdade)
        {
            idade= novaIdade;
        }

        public virtual void Apresentar()
        {
            Console.WriteLine("Nome: " + GetNome());
            Console.WriteLine("Idade: " + Idade);
        }
        public virtual void Apresentar(bool mostrarTipo)
        {
            Apresentar();

            if (mostrarTipo)

            {
                Console.WriteLine("Tipo: Pessoa");
            }
            
        }

    }
}
