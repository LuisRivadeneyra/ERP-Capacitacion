using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Summit.Capacitacion.Entities.Cap
{
    public class CapUsuario
    {
        public int IdUsuario { get; set; }
        public string Codigo { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public string Cargo { get; set; }
        public bool FlagActivo { get; set; }
        public DateTime? AudFechaReg { get; set; }
        public int AudUsuarioReg { get; set; }
        public int AudUsuarioMod { get; set; }
    }
}
