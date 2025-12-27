namespace Ejercicio_1___Pilas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<string> Platos = new Stack<string>();

            Console.WriteLine("Se lavó el plato 1");
            Platos.Push("Plato 1");            
            Console.WriteLine("Se lavó el plato 2");
            Platos.Push("Plato 2");            
            Console.WriteLine("Se lavó el plato 3");
            Platos.Push("Plato 3");

            Console.WriteLine($"Hay {Platos.Count()} platos lavados.");
            Console.WriteLine("Utilizar un plato");
            Platos.Pop();
            Console.WriteLine($"El último plato en la pila es: {Platos.Peek()}");
            Console.ReadKey();
        }
    }
}
