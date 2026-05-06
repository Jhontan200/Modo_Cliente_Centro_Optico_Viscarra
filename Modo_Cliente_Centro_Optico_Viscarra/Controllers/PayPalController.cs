using Modo_Cliente_Centro_Optico_Viscarra.Models;
using Modo_Cliente_Centro_Optico_Viscarra.Services;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Modo_Cliente_Centro_Optico_Viscarra.Controllers
{
    public class PayPalController : Controller
    {
        private PayPalService _payPalService = new PayPalService();
        private CentroOpticoEntities db = new CentroOpticoEntities();

        public async Task<ActionResult> Pagar(decimal monto, string nombre, string producto)
        {
            if (monto == 0) return Content("Error: El monto no puede ser 0");

            string descripcionOrden = $"Pedido de {nombre} - {producto}";

            string urlAprobacion = await _payPalService.CrearOrden(monto, descripcionOrden);

            if (!string.IsNullOrEmpty(urlAprobacion))
            {
                return Redirect(urlAprobacion);
            }

            return Content("Error al comunicarse con PayPal");
        }

        // AGREGAMOS PayerID como parámetro, PayPal lo envía automáticamente
        public ActionResult Success(string token, string PayerID)
        {
            int pedidoIDFinal = 0;

            if (Session["PedidoTempID"] != null)
            {
                int pedidoID = (int)Session["PedidoTempID"];
                pedidoIDFinal = pedidoID; // Guardamos el ID para la redirección final

                var pedido = db.Pedidos.Find(pedidoID);
                var pago = db.Pagos.FirstOrDefault(p => p.PedidoID == pedidoID);

                if (pedido != null && pago != null)
                {
                    // 1. Actualizar estados
                    pedido.EstadoPedido = "PROCESANDO";
                    pago.EstadoPago = "PAGADO";
                    pago.FechaPago = DateTime.Now;
                    pago.PayPalOrderID = token;
                    pago.TransaccionID = PayerID;

                    db.Entry(pedido).State = EntityState.Modified;
                    db.Entry(pago).State = EntityState.Modified;
                    db.SaveChanges();
                }

                // Limpiamos la sesión del carrito
                Session["PedidoTempID"] = null;
                Session["Carrito"] = null;
                Session["CarritoCantidad"] = 0;
            }

            if (pedidoIDFinal > 0)
            {
                // IMPORTANTE: Redirigimos a la acción Confirmacion del CheckoutController
                // Esto asegura que se use la lógica de carga de datos y la vista que ya configuramos
                return RedirectToAction("Confirmacion", "Checkout", new { id = pedidoIDFinal });
            }

            return RedirectToAction("Index", "Home");
        }

        public ActionResult Cancel()
        {
            // Opcional: Si cancela, podrías buscar el pedido y marcarlo como "CANCELADO" 
            // para que no quede como "PROCESANDO" en el Admin.
            return Content("<h3>El usuario canceló la compra en PayPal.</h3> <a href='/Carrito/Index'>Volver al carrito</a>");
        }
    }
}