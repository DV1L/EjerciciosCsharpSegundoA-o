namespace EjerciciosArrays
{
    internal class Program
    {

        static void Main(string[] args)
        {
            //1. Crea un array de 10 posiciones con valores puestos por ti y muestra el array.

            string[] valores = new string[] { "David", "Valentina", "Mary", "Daniel", "Lissi", "Ethan", "Óscar", "Fernanda", "Laura", "Marlon" };

            for (int i = 0; i < valores.Length; i++)
            {
                Console.WriteLine(valores[i]);
            }

            //2. Crea un array de 5 posiciones, pide los valores por consola y muestra el array.

            int[] números = new int[5];

            Console.Write($"Ingrese los 5 valores del array: ");

            for (int i = 0; i < números.Length; i++)
            {
                Console.WriteLine(números[i]);
            }

            //3. Sumar los valores de un array y mostrar el resultado.

            double[] ventas = new double[] { 25.5, 4.5, 4.5, 15.5, 10.5 };
            double suma = 0;

            for (int i = 0; i < ventas.Length; i++)
            {
                suma += ventas[i];
            }
            Console.WriteLine($"La suma es: {suma}");

            //4. Cree un programa que solicite 5 calificaciones y al final imprima todas las calificaciones y el promedio de estas.

            double[] calificaciones = new double[3];
            suma = 0;

            for (int i = 0; i < calificaciones.Length; i++)
            {
                Console.Write("Ingrese la calificación: ");
                calificaciones[i] = double.Parse(Console.ReadLine());
            }

            for (int i = 0; i < calificaciones.Length; i++)
            {
                Console.WriteLine(calificaciones[i]);
                suma += calificaciones[i];
            }
            double promedio = suma / 3;
            Console.WriteLine($"El promedio es: {promedio}");

            //5. Pedir un número por teclado y multiplicar todos los valores de un array y mostrar el array.

            int[] tabla = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            int número;

            Console.WriteLine("Ingrese un número: ");
            número = int.Parse(Console.ReadLine());

            for (int i = 0; i < tabla.Length; i++)
            {
                Console.WriteLine($"{número} x { tabla[i]} = { número * tabla[i]}");
            }

            //6. Cree un programa que permita saber cuál es el número mayor y menor de un grupo de números ingresados por el usuario.



            Console.ReadKey();

        }
    }
}
