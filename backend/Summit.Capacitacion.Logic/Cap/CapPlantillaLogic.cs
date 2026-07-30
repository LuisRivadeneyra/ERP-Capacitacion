using Summit.Capacitacion.Data.Cap;
using Summit.Capacitacion.Entities.Cap;
using Summit.Capacitacion.Entities.Dtos.Common;

namespace Summit.Capacitacion.Logic.Cap
{
    public class CapPlantillaLogic
    {
        private readonly CapPlantillaData _data = new CapPlantillaData();

        public List<CapPlantilla> ObtenerLista()
        {
            return _data.ObtenerLista();
        }

        public CapPlantilla ObtenerItem(int id)
        {
            if (id <= 0)
                return new CapPlantilla();

            return _data.ObtenerItem(id);
        }

        public ReturnValue Registrar(CapPlantilla item)
        {
            if (string.IsNullOrWhiteSpace(item.Nombre))
                return new ReturnValue { Success = false, Message = "El nombre es obligatorio" };

            if (string.IsNullOrWhiteSpace(item.Tipo))
                return new ReturnValue { Success = false, Message = "El tipo es obligatorio" };

            if (string.IsNullOrWhiteSpace(item.Asunto))
                return new ReturnValue { Success = false, Message = "El asunto es obligatorio" };

            if (string.IsNullOrWhiteSpace(item.Contenido))
                return new ReturnValue { Success = false, Message = "El contenido es obligatorio" };

            return _data.Registrar(item);
        }

        public ReturnValue Actualizar(CapPlantilla item)
        {
            if (item.IdPlantilla <= 0)
                return new ReturnValue { Success = false, Message = "Id inválido" };

            return _data.Actualizar(item);
        }

        public ReturnValue Eliminar(int id)
        {
            if (id <= 0)
                return new ReturnValue { Success = false, Message = "Id inválido" };

            return _data.Eliminar(id);
        }
    }
}