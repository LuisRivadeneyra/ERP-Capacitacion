using Microsoft.AspNetCore.Mvc;
using Summit.Capacitacion.Logic.Cap;
using Summit.Capacitacion.Entities.Cap;
using Summit.Capacitacion.Entities.Dtos.Cap;
using Summit.Capacitacion.Entities.Dtos.Common;

namespace Summit.Capacitacion.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CapUsuarioController : ControllerBase
{
    private readonly CapUsuarioLogic _logic;
    private readonly ILogger<CapUsuarioController> _logger;

    public CapUsuarioController(
        CapUsuarioLogic logic,
        ILogger<CapUsuarioController> logger)
    {
        _logic = logic;
        _logger = logger;
    }

    
    // Obtiene lista de usuarios
    
    [HttpGet]
    public ActionResult<PaginatedResponseDto<CapUsuario>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = "")
    {
        var list = _logic.ObtenerLista(0, search);
        var total = list.Count;

        var paged = list
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return Ok(new PaginatedResponseDto<CapUsuario>
        {
            Data = paged,
            Page = page,
            PageSize = pageSize,
            Total = total,
            Message = "OK"
        });
    }

    
    // Obtener usuario por id
    
    [HttpGet("{id:int}")]
    public ActionResult<ApiResponseDto<CapUsuario>> GetOne(int id)
    {
        var item = _logic.ObtenerItem(id);

        if (item == null || item.IdUsuario == 0)
        {
            return NotFound(new ApiResponseDto<CapUsuario>
            {
                Success = false,
                Message = "Usuario no encontrado",
                Data = null
            });
        }

        return Ok(new ApiResponseDto<CapUsuario>
        {
            Success = true,
            Message = "OK",
            Data = item
        });
    }

    
    // Para crear nuevo usuario
    
    [HttpPost]
    public ActionResult<ApiResponseDto<CapUsuario>> Create(
        [FromBody] CreateCapUsuarioRequestDto req)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var nuevo = new CapUsuario
        {
            Codigo = req.Codigo?.Trim(),
            Nombres = req.Nombres?.Trim(),
            Apellidos = req.Apellidos?.Trim(),
            Email = req.Email?.Trim().ToLower(),
            Telefono = req.Telefono?.Trim(),
            Cargo = req.Cargo?.Trim(),
            AudUsuarioReg = 1 
        };

        var res = _logic.Registrar(nuevo);

        if (!res.Success)
        {
            return BadRequest(new ApiResponseDto<CapUsuario>
            {
                Success = false,
                Message = res.Message
            });
        }

        return Ok(new ApiResponseDto<CapUsuario>
        {
            Success = true,
            Message = res.Message,
            Data = nuevo
        });
    }

    
    // Para actualizar datos de un usuario
    
    [HttpPut("{id:int}")]
    public ActionResult<ApiResponseDto<object>> Update(
        int id,
        [FromBody] UpdateCapUsuarioRequestDto req)
    {
        var item = new CapUsuario
        {
            IdUsuario = id,
            Codigo = req.Codigo?.Trim(),
            Nombres = req.Nombres?.Trim(),
            Apellidos = req.Apellidos?.Trim(),
            Email = req.Email?.Trim().ToLower(),
            Telefono = req.Telefono?.Trim(),
            Cargo = req.Cargo?.Trim(),
            AudUsuarioMod = 1
        };

        var res = _logic.Actualizar(item);

        if (!res.Success)
        {
            return BadRequest(new ApiResponseDto<object>
            {
                Success = false,
                Message = res.Message
            });
        }

        return Ok(new ApiResponseDto<object>
        {
            Success = true,
            Message = res.Message
        });
    }

    
    // para eliminar un registro
    
    [HttpDelete("{id:int}")]
    public ActionResult<ApiResponseDto<object>> Delete(int id)
    {
        var res = _logic.Eliminar(id, 1);

        if (!res.Success)
        {
            return BadRequest(new ApiResponseDto<object>
            {
                Success = false,
                Message = res.Message
            });
        }

        return Ok(new ApiResponseDto<object>
        {
            Success = true,
            Message = res.Message
        });
    }
}