using Microsoft.AspNetCore.Mvc;
using Summit.Capacitacion.Entities.Cap;
using Summit.Capacitacion.Logic.Cap;

namespace Summit.Capacitacion.Controllers
{
    [ApiController]
    [Route("api/cap/plantilla")]
    public class CapPlantillaController : ControllerBase
    {
        private readonly CapPlantillaLogic _logic = new CapPlantillaLogic();

        [HttpGet]
        public IActionResult Listar()
        {
            var data = _logic.ObtenerLista();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public IActionResult Obtener(int id)
        {
            var item = _logic.ObtenerItem(id);

            if (item == null || item.IdPlantilla == 0)
                return NotFound("Plantilla no encontrada");

            return Ok(item);
        }

        [HttpPost]
        public IActionResult Crear([FromBody] CapPlantilla item)
        {
            var result = _logic.Registrar(item);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("{id}")]
        public IActionResult Actualizar(int id, [FromBody] CapPlantilla item)
        {
            item.IdPlantilla = id;

            var result = _logic.Actualizar(item);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            var result = _logic.Eliminar(id);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}