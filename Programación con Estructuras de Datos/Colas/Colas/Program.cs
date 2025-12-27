namespace Colas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Creamos la estructura de una cola
            Queue<string> Expedientes = new Queue<string>();

            // Agregamos elementos a la cola
            Expedientes.Enqueue("21578020");
            Expedientes.Enqueue("22156545");
            Expedientes.Enqueue("24875966");

            // Mostramos que el expediente está al inicio de la cola
            Console.WriteLine($"El primer expediente es: {Expedientes.Peek()}");

            // Mostramos qué expediente será revisado y eliminado de la cola
            Console.WriteLine($"El expendiente revisado y eliminado es: {Expedientes.Dequeue()}");

            // Utilizamos un foreach para recorrer la cola
            Console.WriteLine("Lista de expedientes actualmente en la cola");

            foreach (string exp in Expedientes)
            {
                Console.WriteLine(exp);
            }

            Console.ReadKey();
        }
    }
}