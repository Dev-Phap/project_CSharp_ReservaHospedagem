using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaHospegaem.Model
{
    public class Reserva
    {
        public List<Pessoa> Hospedes { get; set; }

        public Suite SuiteEscolhida { get; set; }

        public int DiasReservados { get; set; }

        public Reserva(int diasReservados) 
        {
            DiasReservados = diasReservados;
            Hospedes = new List<Pessoa>();
        }

        public bool CadastrarHospedes(List<Pessoa> hospedes)
        {


           
            if (hospedes.Count <= SuiteEscolhida.CapacidadeSuite)
            {

                Console.WriteLine($" Lista de Hospedes ");

                for (int i = 0; i < hospedes.Count; i++)
                {
                    Console.WriteLine($" Hospede Nº {i + 1} - {hospedes[i].Nome} {hospedes[i].SobreNome} (Cadastrado Com Sucesso!) ");

                    Hospedes.Add(hospedes[i]);

                }

                
                Console.WriteLine("");
                Console.WriteLine("");
               
                return true;

            } else
            {

                Console.WriteLine($" O numero de Hospede Excede o limite da capacidade da Suite escolhida ");
                Console.WriteLine($" Mude para suite maior ou Reduza a quantidade de Pessoas ");

                Console.WriteLine("");
                Console.WriteLine("");
               

                return false;
            }
           


        }

        public void CadastrarSuite(Suite Suite)
        {

           
            Console.WriteLine($" A Suite Foi Cadastrada -  {Suite.TipoSuite}, que tem a capacidade de {Suite.CapacidadeSuite} Pessoas, e Custa {Suite.ValorSuite:C} a diária");

            Console.WriteLine("");
            Console.WriteLine("");
            

            SuiteEscolhida = Suite;
            
            
         }

        public int ObterQuantidadeHospedes()
        {

            
            if (Hospedes != null )
            {
                int qtdHospedes = Hospedes.Count;
                return qtdHospedes;
            }
            else {

                return 0;
            }

               
        }

        public decimal CalcularValorEstadia()
        {
           
            if (DiasReservados >= 10)
            {

                decimal valorEstadia = DiasReservados * SuiteEscolhida.ValorSuite;
                decimal valorComDescontoDe10Porcento = valorEstadia - (valorEstadia * (10 / 100));

                return valorComDescontoDe10Porcento;
            }
            else
            {
                decimal valorEstadia = DiasReservados * SuiteEscolhida.ValorSuite;
                return valorEstadia;
            }

            
        }

       

    }
}
