using Microsoft.AspNetCore.Mvc;

namespace Clase_Práctica___Swagger.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TareasController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetTareas()
        {
            var tareas = new List<string> { "Comprar comida", "Estudiar C#", "Ir al gimnasio" };
            return Ok(tareas);
        }
    }
}