namespace PilasTDA
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<Estudiante> estudiantes = new Stack<Estudiante>();

            estudiantes.Push(new Estudiante { Id = 1, Nombre = "David", Edad= 20});
            estudiantes.Push(new Estudiante { Id = 2, Nombre = "Laura", Edad= 19});
            estudiantes.Push(new Estudiante { Id = 3, Nombre = "Kevin", Edad= 23});
            estudiantes.Push(new Estudiante { Id = 4, Nombre = "Óscar", Edad= 25});

            Console.WriteLine($"Actualmente hay {estudiantes.Count()} estudiantes en la fila.");
            Console.WriteLine($"El último estudiante de la pila es: {estudiantes.Peek().Nombre}.");
            Console.WriteLine($"El estudiante {estudiantes.Pop().Nombre} ha salido de la pila.");
            Console.WriteLine($"El último estudiante de la pila es: {estudiantes.Peek().Nombre}.");
            Console.WriteLine($"Quedan {estudiantes.Count()} estudiantes en la pila.");

            Console.ReadKey();
        }
    }
}
