using Microsoft.AspNetCore.Mvc;

namespace Clase_Práctica___Swagger.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EdadController : ControllerBase
    {
        [HttpGet("{edad}")]
        public IActionResult VerificarEdad(int edad)
        {
            return Ok(edad >= 18 ? "Mayor de edad" : "Menor de edad");
        }
    }
}