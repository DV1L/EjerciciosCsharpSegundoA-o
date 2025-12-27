using Microsoft.AspNetCore.Mvc;

namespace Clase_Práctica___Swagger.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BienvenidaController : ControllerBase
    {
        [HttpGet("{nombre}")]
        public IActionResult GetMensaje(string nombre)
        {
            return Ok($"¡Bienvenido, {nombre}!");
        }
    }
}