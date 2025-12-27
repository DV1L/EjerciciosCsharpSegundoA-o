namespace SistemaDeGestiónDeDespachoDePaquetes
{
    internal class Program
    {
        static Stack<string> PilaPaquetes = new Stack<string>();
        
        static void AgregarPaquete(string paquete)
        {
            PilaPaquetes.Push(paquete);
        }

        static void MostrarÚltimoPaquete()
        {
            if(PilaPaquetes.Count() > 0)
            {
                Console.WriteLine($"El último paquete de la pila es: {PilaPaquetes.Peek()}");
            }
            else
            {
                Console.WriteLine("No hay paquetes en la pila.");
            }
        }

        static void EliminarPaquete()
        {
            if(PilaPaquetes.Count() == 0)
            {
                Console.WriteLine("No hay paquetes en la pila.");
            }
            else
            {
                Console.WriteLine($"Se eliminó el paquete {PilaPaquetes.Pop()} de la fila.");
            }

        }
        static void Main(string[] args)
        {
            AgregarPaquete("Paquete 1");
            AgregarPaquete("Paquete 2");
            AgregarPaquete("Paquete 3");
            MostrarÚltimoPaquete();
            EliminarPaquete();
            MostrarÚltimoPaquete();

            Console.ReadKey();
        }
    }
}
