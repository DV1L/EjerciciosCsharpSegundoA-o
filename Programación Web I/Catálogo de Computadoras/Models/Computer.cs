namespace Catálogo_de_Computadoras.Models
{
    public class Computer
    {
        public int Id { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
    }
}
