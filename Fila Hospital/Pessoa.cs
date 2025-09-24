using System;
using System.Collections.Generic;
using System.Linq;

namespace thaina
{
    public class Pessoa
    {
        
        public string nome;
        public bool Pref;

        
        public void Dados()
        {
            Console.Write("Digite o nome do paciente: ");
            this.nome = Console.ReadLine();

           
            string resposta;
            do
            {
                Console.Write("O paciente é preferencial? (S/N): ");
                resposta = Console.ReadLine().ToUpper();
                if (resposta != "S" && resposta != "N")
                {
                    Console.WriteLine("Opção inválida. Por favor, digite 'S' para sim ou 'N' para não.");
                }
            } while (resposta != "S" && resposta != "N");

          
            this.Pref = (resposta == "S");
        }
    }
}