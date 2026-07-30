using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Summit.Capacitacion.Entities.Cap
{
    public class CapVariablePlantilla
    {
        public int IdVariable { get; set; }
        public string Nombre { get; set; }
        public string Codigo { get; set; }
        public string Categoria { get; set; }
        public bool FlagActivo { get; set; }
    }
}
