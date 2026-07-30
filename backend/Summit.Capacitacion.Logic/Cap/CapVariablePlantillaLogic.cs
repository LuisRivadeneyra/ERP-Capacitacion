using Summit.Capacitacion.Data.Cap;
using Summit.Capacitacion.Entities.Cap;

namespace Summit.Capacitacion.Logic.Cap
{
    public class CapVariablePlantillaLogic
    {
        private readonly CapVariablePlantillaData _data = new CapVariablePlantillaData();

        public List<CapVariablePlantilla> ObtenerLista()
        {
            return _data.ObtenerLista();
        }

        public List<CapVariablePlantilla> ObtenerPorCategoria(string categoria)
        {
            var lista = _data.ObtenerLista();

            if (string.IsNullOrWhiteSpace(categoria))
                return lista;

            return lista
                .Where(x => x.Categoria != null &&
                            x.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}