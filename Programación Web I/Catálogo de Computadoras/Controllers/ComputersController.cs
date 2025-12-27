using Catálogo_de_Computadoras.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Catálogo_de_Computadoras.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComputersController : ControllerBase
    {
        // Lista de computadoras simulando una base de datos temporal
        private static List<Computer> computers = new List<Computer>
        {
            new Computer { Id = 1, Marca = "Dell", Modelo = "XPS 15", Precio = 1500, Stock = 10 },
            new Computer { Id = 2, Marca = "HP", Modelo = "Pavilion", Precio = 1200, Stock = 5 }
        };

        // Método para obtener todas las computadoras
        [HttpGet]
        public ActionResult<IEnumerable<Computer>> GetAllComputers()
        {
            return Ok(computers);
        }

        // Método para obtener una computadora específica por Id
        [HttpGet("{id}")]
        public ActionResult<Computer> GetComputerById(int id)
        {
            var computer = computers.FirstOrDefault(c => c.Id == id);
            if (computer == null)
            {
                return NotFound("Computadora no encontrada.");
            }
            return Ok(computer);
        }

        // Método para agregar una nueva computadora
        [HttpPost]
        public ActionResult AddComputer([FromBody] Computer newComputer)
        {
            if (newComputer == null || string.IsNullOrWhiteSpace(newComputer.Marca) || string.IsNullOrWhiteSpace(newComputer.Modelo))
            {
                return BadRequest("Datos del PC no válidos.");
            }
            newComputer.Id = computers.Count + 1;
            computers.Add(newComputer);
            return CreatedAtAction(nameof(GetComputerById), new { id = newComputer.Id }, newComputer);
        }

        // Método para actualizar una computadora existente
        [HttpPut("{id}")]
        public ActionResult UpdateComputer(int id, [FromBody] Computer updatedComputer)
        {
            var computer = computers.FirstOrDefault(c => c.Id == id);
            if (computer == null)
            {
                return NotFound("Computadora no encontrada.");
            }
            if (string.IsNullOrWhiteSpace(updatedComputer.Marca) || string.IsNullOrWhiteSpace(updatedComputer.Modelo))
            {
                return BadRequest("Datos del PC no válidos.");
            }
            computer.Marca = updatedComputer.Marca;
            computer.Modelo = updatedComputer.Modelo;
            computer.Precio = updatedComputer.Precio;
            computer.Stock = updatedComputer.Stock;
            return NoContent();
        }

        // Método para eliminar una computadora por Id
        [HttpDelete("{id}")]
        public ActionResult DeleteComputer(int id)
        {
            var computer = computers.FirstOrDefault(c => c.Id == id);
            if (computer == null)
            {
                return NotFound("Computadora no encontrada.");
            }
            computers.Remove(computer);
            return NoContent();
        }
    }
}
