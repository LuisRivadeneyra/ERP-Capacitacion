using Microsoft.AspNetCore.Mvc;
using Summit.Capacitacion.Logic.Cap;

namespace Summit.Capacitacion.Controllers
{
    [ApiController]
    [Route("api/cap/variable-plantilla")]
    public class CapVariablePlantillaController : ControllerBase
    {
        private readonly CapVariablePlantillaLogic _logic = new CapVariablePlantillaLogic();

        [HttpGet]
        public IActionResult Listar()
        {
            var data = _logic.ObtenerLista();
            return Ok(data);
        }

        [HttpGet("categoria/{categoria}")]
        public IActionResult ListarPorCategoria(string categoria)
        {
            var data = _logic.ObtenerPorCategoria(categoria);
            return Ok(data);
        }
    }
}