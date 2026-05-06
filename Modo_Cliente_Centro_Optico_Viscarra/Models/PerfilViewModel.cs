using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Modo_Cliente_Centro_Optico_Viscarra.Models
{
    public class PerfilViewModel
    {
        public int UsuarioID { get; set; }
        public string Nombres { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
        public string CI { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}