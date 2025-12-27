namespace SimulaciónDeLlamadas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<string> llamadas = new Stack<string>();

            Console.WriteLine("Esperando llamadas...");
            Console.WriteLine("Nueva llamada del número 8445-0365");
            llamadas.Push ("Llamada 1");
            Console.WriteLine("Nueva llamada del número 8796-0123");
            llamadas.Push ("Llamada 2");
            Console.WriteLine("Nueva llamada del número 8190-5235");
            llamadas.Push ("Llamada 3");

            Console.WriteLine($"Hay un total de {llamadas.Count()} llamadas.");
            Console.WriteLine($"Atendiendo la: {llamadas.Pop()}.");
            Console.WriteLine($"La siguiente llamada en espera es: {llamadas.Peek()}");
            
            Console.WriteLine($"Hay un total de {llamadas.Count()} llamadas.");
            Console.WriteLine($"Atendiendo la: {llamadas.Pop()}.");
            Console.WriteLine($"La siguiente llamada en espera es: {llamadas.Peek()}");
            
            Console.WriteLine($"Hay un total de {llamadas.Count()} llamadas.");
            Console.WriteLine($"Atendiendo la: {llamadas.Pop()}.");
            Console.Write("Se han atendido todas las llamadas.");
                
            Console.ReadKey();
        }
    }
}
