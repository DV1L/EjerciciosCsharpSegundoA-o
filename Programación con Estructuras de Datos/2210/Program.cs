namespace _2210
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SortedList miListaOrdenada = new SortedList();
            miListaOrdenada.Add("L", "Lunes");
            miListaOrdenada.Add("M", "Martes");
            miListaOrdenada.Add("X", "Miércoles");
            miListaOrdenada.Add("J", "Jueves");
            miListaOrdenada.Add("V", "Viernes");
            miListaOrdenada.Add("S", "Sábado");
            miListaOrdenada.Add("D", "Domingo");
            
            //Mostrar las propiedades y valores de la lista ordenada
            Console.WriteLine(miListaOrdenada);
            Console.WriteLine($"Contar: {miListaOrdenada.Count}");
            Console.WriteLine($"Capacidad: {miListaOrdenada.Capacity}");

            //Imprimir las claves y valores
            Console.WriteLine("Claves y Valores");
            ImprimirClavesYValores(miListaOrdenada);

            //Otras formas de acceder a las claves y valores
            Console.WriteLine($"Significado de \"X\": {miListaOrdenada.GetByIndex(miListaOrdenada.IndexOfKey("X"))}");
            Console.WriteLine($"También se puede obtener con corchetes {miListaOrdenada["X"]}");

            private static void ImprimirClavesYValores(SortedList lista)
            {
                Console.WriteLine("\t Clave - \t Valor");
                for (int i = 0; i < lista.Count; i++)
                {
                    Console.WriteLine($"\t {lista.GetKey(i)}: \t {lista.GetByIndex(i)}");
                }

                Console.WriteLine();
            }

            Console.ReadKey();
        }
    }
}
