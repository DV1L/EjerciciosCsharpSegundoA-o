using Microsoft.AspNetCore.Mvc;

namespace Clase_Práctica___Swagger.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductoController : ControllerBase
    {
        [HttpGet("{id}")]
        public IActionResult GetProducto(int id)
        {
            var producto = new { Id = id, Nombre = "Producto Genérico", Precio = 99.99 };
            return Ok(producto);
        }
    }
}