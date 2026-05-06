using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Modo_Cliente_Centro_Optico_Viscarra.Models
{
    public class CheckoutViewModel
    {
        public List<Metodos_Pago> MetodosPago { get; set; }
        public List<Direcciones> DireccionesUsuario { get; set; }

        public decimal TotalCalculado { get; set; }
    }
}