using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clase_Práctica
{
    public class Productos
    {
        public Producto ObtenerProducto(int id)
        {
            return new Producto
            {
                Id = id,
                Nombre = "Producto de ejemplo",
                Precio = 19.99
            };
        }
    }

        public class Producto
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
            public double Precio { get; set; }
        }
}
