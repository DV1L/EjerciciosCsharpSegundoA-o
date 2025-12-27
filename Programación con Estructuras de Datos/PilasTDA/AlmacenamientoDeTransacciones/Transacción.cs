using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlmacenamientoDeTransacciones
{
    public class Transacción
    {
        public string Nombre {  get; set; }

        public string Tipo { get; set; }
        
        public int Monto { get; set; }
    }
}
