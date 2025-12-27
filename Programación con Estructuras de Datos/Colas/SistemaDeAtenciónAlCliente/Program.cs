namespace SistemaDeAtenciónAlCliente
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<string> clientes = new Queue<string>();

            clientes.Enqueue("Marco");
            clientes.Enqueue("Liliam");
            clientes.Enqueue("Ethan");
            clientes.Enqueue("Ashley");
            clientes.Enqueue("Leo");
            clientes.Enqueue("Mónica");


            Console.WriteLine($"Hay un total de: {clientes.Count()} clientes.");

            Console.WriteLine($"El primer cliente es:  {clientes.Peek()}");

            Console.WriteLine($"Fue atendido el cliente: {clientes.Dequeue()}");

            Console.WriteLine($"Lista de clientes por atender: ");


            foreach (string c in clientes)
            {
                Console.WriteLine(c);
            }

            Console.ReadKey();
        }
    }
}
