using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clase_Práctica
{
    public class Edad
    {
        public string VerificarEdad(int edad)
        {
            if (edad >= 18)
            {
                return "Eres mayor de edad.";
            }
            else
            {
                return "Eres menor de edad.";
            }
        }
    }
}
