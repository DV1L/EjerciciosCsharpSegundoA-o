using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clase_Práctica
{
    public class Conversor
    {
        private const double TasaConversion = 0.85;

        public double ConvertirADolaresAEuros(double dolares)
        {
            return dolares * TasaConversion;
        }
    }

}
