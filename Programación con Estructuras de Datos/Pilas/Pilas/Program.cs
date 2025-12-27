namespace Pilas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<string> miPila = new Stack<string>();

            miPila.Push("Valentina");
            miPila.Push("Daniel");
            miPila.Push("Maricel");            
            miPila.Push("Linda");

            Console.WriteLine($"El último nombre insertado es: {miPila.Peek()}");
            Console.WriteLine($"El último nombre insertado (otra vez) es: {miPila.Pop()}");
            Console.WriteLine($"El último nombre en la pila es: {miPila.Peek()}");
            
            Console.ReadKey();
        }
    }
}
