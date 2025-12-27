using Microsoft.AspNetCore.Mvc;

namespace Clase_Práctica___Swagger.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SumaController : ControllerBase
    {
        [HttpGet("{num1}/{num2}")]
        public IActionResult Sumar(int num1, int num2)
        {
            int suma = num1 + num2;
            return Ok(new { Num1 = num1, Num2 = num2, Suma = suma });
        }
    }
}