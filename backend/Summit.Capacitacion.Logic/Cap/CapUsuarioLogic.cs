using Summit.Capacitacion.Data.Cap;
using Summit.Capacitacion.Entities.Cap;
using Summit.Capacitacion.Entities.Dtos.Common;
using System.Linq;

namespace Summit.Capacitacion.Logic.Cap;

public class CapUsuarioLogic
{
    private readonly CapUsuarioData _data = new CapUsuarioData();

    // para listar usuarios
    
    public List<CapUsuario> ObtenerLista(int id = 0, string filtro = "")
    {
        filtro = (filtro ?? "").Trim();
        return _data.ObtenerLista(id, filtro);
    }

    
    // para obtener un usuario por su id
    public CapUsuario ObtenerItem(int id)
    {
        if (id <= 0)
            return new CapUsuario();

        var lista = _data.ObtenerLista(id, "");
        return lista.FirstOrDefault() ?? new CapUsuario();
    }

    // 
    // Registrar
    
    public ReturnValue Registrar(CapUsuario item)
    {
        if (string.IsNullOrWhiteSpace(item.Nombres))
            return new ReturnValue { Success = false, Message = "Nombres requerido" };

        if (string.IsNullOrWhiteSpace(item.Email))
            return new ReturnValue { Success = false, Message = "Email requerido" };

        return _data.Registrar(item);
    }

    
    // Actualizar
    
    public ReturnValue Actualizar(CapUsuario item)
    {
        if (item.IdUsuario <= 0)
            return new ReturnValue { Success = false, Message = "ID inválido" };

        return _data.Actualizar(item);
    }

    
    // Eliminarr
    
    public ReturnValue Eliminar(int id, int audUsuario)
    {
        if (id <= 0)
            return new ReturnValue { Success = false, Message = "ID inválido" };

        return _data.Eliminar(id, audUsuario);
    }
}