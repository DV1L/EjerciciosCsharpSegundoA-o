using System.Diagnostics;

namespace AlmacenamientoDeTransacciones
{
    internal class Program
    {
        static Stack<Transacción> PilaTransacción= new Stack<Transacción>();

        static void AgregarTransacción(Transacción transac)
        {
            PilaTransacción.Push(transac);
        }

        static void MostrarTransacción()
        {
            if (PilaTransacción.Count() >0)
            {
                Console.WriteLine($"Hay un total de {PilaTransacción.Count()} transacciones realizadas.");
            }
            else
            {
                Console.WriteLine("No hay ninguna transacción pendiente.");
            }
        }

        static void DetallesTransacción()
        {
            if (PilaTransacción.Count() <0)
            {
                Console.WriteLine($"Detalles de la última transacción./n ================================== /n Nombre: {PilaTransacción.Peek().Nombre} /n Tipo: {PilaTransacción.Peek().Tipo} /n Monto: {PilaTransacción.Peek().Monto}");
            }
            else
            {
                Console.WriteLine("No hay ninguna transacción pendiente.");
            }
        }

        static void EliminarTransacción()
        {
            if (PilaTransacción.Count() ==0)
            {
                Console.WriteLine("No hay ninguna transacción pendiente.");
            }
            else
            {
                Console.WriteLine($"Se eliminó de la Pila: {PilaTransacción.Pop}.");
            }
        }

        static void Main(string[] args)
        {
            Transacción transac = new Transacción { Nombre = "Pago de Energía Eléctrica", Tipo = "Débito", Monto = 450 };
            
            MostrarTransacción();
            DetallesTransacción();
            EliminarTransacción();
        }
    }
}
