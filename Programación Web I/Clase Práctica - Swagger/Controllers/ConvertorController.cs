using Microsoft.AspNetCore.Mvc;

namespace Clase_Práctica___Swagger.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConversorController : ControllerBase
    {
        [HttpGet("{dolares}")]
        public IActionResult ConvertirMoneda(double dolares)
        {
            double euros = dolares * 0.85;
            return Ok(new { Dolares = dolares, Euros = euros });
        }
    }
}