namespace Ejercicio_2___Tareas_Pendientes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<string> Tareas = new Stack<string>();

            Console.WriteLine("Se añadió la tarea: Redactar informes.");
            Tareas.Push("Redactar informes");
            Console.WriteLine("Se añadió la tarea: Elaborar diagramas.");
            Tareas.Push("Elaborar diagramas");
            Console.WriteLine("Se añadió la tarea: Crear presentación.");
            Tareas.Push("Crear presentación");

            Console.WriteLine($"Hay un total de {Tareas.Count()} tareas pendientes.");
            Console.WriteLine($"Se completó una tarea: {Tareas.Pop()}.");
            Console.WriteLine($"La última tarea pendiente es: {Tareas.Peek()}");

            Console.WriteLine($"Hay un total de {Tareas.Count()} tareas pendientes.");
            Console.WriteLine($"Se completó una tarea: {Tareas.Pop()}.");
            Console.WriteLine($"La última tarea pendiente es: {Tareas.Peek()}");
            
            Console.WriteLine($"Hay un total de {Tareas.Count()} tareas pendientes.");
            Console.WriteLine($"Se completó una tarea: {Tareas.Pop()}.");
        }
    }
}
