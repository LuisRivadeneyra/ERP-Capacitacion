using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Summit.Capacitacion.Entities.Cap
{
    public class CapPlantilla
    {
        public int IdPlantilla { get; set; }
        public string Nombre { get; set; }
        public string Tipo { get; set; }
        public string Asunto { get; set; }
        public string Contenido { get; set; }
        public string Idioma { get; set; }
        public bool FlagPago { get; set; }
        public bool FlagActivo { get; set; }
    }
}
