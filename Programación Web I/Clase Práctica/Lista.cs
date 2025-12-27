using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clase_Práctica
{
    public class Lista
    {
        public List<string> GetTareas()
        {
            return new List<string>
             {
                "Tarea 1: Comprar comida",
                "Tarea 2: Limpiar la casa",
                "Tarea 3: Llamar al banco"
            };
        }
    }
}
