using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaHospegaem.Model
{
    public class Suite
    {

        public string TipoSuite { get; set; }

        public int CapacidadeSuite { get; set; }

        public decimal ValorSuite { get; set; }

        public Suite(string tipoSuite, int capacidadeSuite, decimal valorSuite)
        {
            TipoSuite = tipoSuite;
            CapacidadeSuite = capacidadeSuite;
            ValorSuite = valorSuite;

        }

    }
}
