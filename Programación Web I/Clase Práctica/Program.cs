namespace Clase_Práctica
{
    class Program
    {
        static void Main(string[] args)
        {
            // Ejercicio 1: Mensaje de Bienvenida
            Console.Write("Ingresa tu nombre: ");
            string nombre = Console.ReadLine();
            var bienvenida = new Bienvenida();
            Console.WriteLine(bienvenida.GetBienvenida(nombre));

            // Ejercicio 2: Lista de Tareas Pendientes
            var lista = new Lista();
            var listaTareas = lista.GetTareas();
            Console.WriteLine("\nLista de Tareas Pendientes:");
            foreach (var tarea in listaTareas)
            {
                Console.WriteLine(tarea);
            }

            // Ejercicio 3: Obtener Detalles de un Producto
            Console.Write("\nIngresa el ID del producto: ");
            int idProducto = int.Parse(Console.ReadLine());
            var productos = new Productos();
            var producto = productos.ObtenerProducto(idProducto);
            Console.WriteLine($"\nProducto ID: {producto.Id}");
            Console.WriteLine($"Nombre: {producto.Nombre}");
            Console.WriteLine($"Precio: ${producto.Precio}");

            // Ejercicio 4: Convertir Moneda
            Console.Write("\nIngresa la cantidad en dólares: ");
            double dolares = double.Parse(Console.ReadLine());
            var conversor = new Conversor();
            double euros = conversor.ConvertirADolaresAEuros(dolares);
            Console.WriteLine($"\n{dolares} dólares son {euros} euros.");

            // Ejercicio 5: Verificar la Edad
            Console.Write("\nIngresa tu edad: ");
            int edad = int.Parse(Console.ReadLine());
            var edadService = new Edad();
            Console.WriteLine(edadService.VerificarEdad(edad));

            // Ejercicio 6: Suma de Dos Números
            Console.Write("\nIngresa el primer número: ");
            int num1 = int.Parse(Console.ReadLine());
            Console.Write("Ingresa el segundo número: ");
            int num2 = int.Parse(Console.ReadLine());
            var sumaService = new Suma();
            int suma = sumaService.Sumar(num1, num2);
            Console.WriteLine($"\nLa suma de {num1} y {num2} es: {suma}");
        }
    }
}
