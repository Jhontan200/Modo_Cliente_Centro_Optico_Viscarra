using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Modo_Cliente_Centro_Optico_Viscarra.Models
{
    public class LoginVM
    {
        [Required, EmailAddress]
        public string Correo { get; set; }

        [Required, DataType(DataType.Password)]
        public string Password { get; set; }
    }
}