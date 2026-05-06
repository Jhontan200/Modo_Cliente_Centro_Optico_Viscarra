using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Modo_Cliente_Centro_Optico_Viscarra.Models
{
    public class CarritoItemVM
    {
        public int ProductoID { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }
        public string ImagenUrl { get; set; }

        // Propiedad calculada
        public decimal SubTotal
        {
            get { return Precio * Cantidad; }
        }
    }
}