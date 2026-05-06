using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Modo_Cliente_Centro_Optico_Viscarra.Models
{
    public class PedidoViewModel
    {
        public int PedidoID { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; }
        public string Usuario { get; set; }
        public string MetodoPago { get; set; } // <--- Aquí está la clave del error CS0117
        public List<DetallePedidoVM> Detalles { get; set; }
    }

    public class DetallePedidoVM
    {
        public string Producto { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
        public string Imagen { get; set; }
    }
}