using Modo_Cliente_Centro_Optico_Viscarra.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity; // Asegúrate de que esta línea esté presente

namespace Modo_Cliente_Centro_Optico_Viscarra.Controllers
{
    public class PedidosController : Controller
    {
        private CentroOpticoEntities db = new CentroOpticoEntities();

        // 1. LISTADO DE PEDIDOS (HISTORIAL DE COMPRAS)
        // GET: /Pedidos/Index
        public ActionResult Index()
        {
            if (Session["UsuarioID"] == null)
            {
                return RedirectToAction("Login", "Cuenta", new { returnUrl = Url.Action("Index", "Pedidos") });
            }

            int usuarioID = Convert.ToInt32(Session["UsuarioID"]);

            // Solo mostramos pedidos en estados válidos
            string[] estadosVisibles = { "PROCESANDO", "ENTREGADO", "ENVIADO", "CANCELADO" };

            var pedidos = db.Pedidos
                .Where(p => p.UsuarioID == usuarioID && estadosVisibles.Contains(p.EstadoPedido))
                .ToList() // Ejecutamos ToList aquí para que el mapeo posterior sea en memoria y no falle LINQ to Entities
                .Select(p => new PedidoViewModel
                {
                    PedidoID = p.PedidoID,
                    Fecha = p.Fecha ?? DateTime.Now,
                    Total = p.Total,
                    Estado = p.EstadoPedido,
                    Usuario = p.Usuarios != null ? p.Usuarios.Correo : "Sin correo",
                    MetodoPago = p.Pagos.FirstOrDefault() != null && p.Pagos.FirstOrDefault().Metodos_Pago != null
                                 ? p.Pagos.FirstOrDefault().Metodos_Pago.Nombre
                                 : "Pendiente"
                })
                .OrderByDescending(p => p.Fecha)
                .ToList();

            return View(pedidos);
        }

        // 2. DETALLE DE UN PEDIDO ESPECÍFICO
        // GET: /Pedidos/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            if (Session["UsuarioID"] == null) return RedirectToAction("Login", "Cuenta");

            int usuarioID = Convert.ToInt32(Session["UsuarioID"]);

            // CORRECCIÓN: Se usan strings para los Includes para evitar el error de "expresión lambda no es un tipo delegado"
            // Esto permite cargar Productos dentro de Detalle y Metodos_Pago dentro de Pagos correctamente.
            var pedido = db.Pedidos
                           .Include("Detalle_Pedido.Productos")
                           .Include("Pagos.Metodos_Pago")
                           .FirstOrDefault(p => p.PedidoID == id && p.UsuarioID == usuarioID);

            if (pedido == null) return HttpNotFound();

            var model = new PedidoViewModel
            {
                PedidoID = pedido.PedidoID,
                Fecha = pedido.Fecha ?? DateTime.Now,
                Total = pedido.Total,
                Estado = pedido.EstadoPedido,
                Usuario = pedido.Usuarios != null ? pedido.Usuarios.Correo : "Sin correo",
                MetodoPago = pedido.Pagos.FirstOrDefault() != null && pedido.Pagos.FirstOrDefault().Metodos_Pago != null
                             ? pedido.Pagos.FirstOrDefault().Metodos_Pago.Nombre
                             : "Pendiente",

                // Mapeamos los detalles (aquí es donde se ven los productos comprados)
                Detalles = pedido.Detalle_Pedido
                    .Where(d => d.Activo == true) // Filtramos solo los detalles activos
                    .Select(d => new DetallePedidoVM
                    {
                        Producto = d.Productos != null ? d.Productos.Nombre : "Producto no encontrado",
                        Cantidad = d.Cantidad ?? 0,          // CORRECCIÓN: int? a int
                        Precio = d.PrecioUnitario ?? 0m,     // CORRECCIÓN: decimal? a decimal
                        Imagen = d.Productos != null ? d.Productos.ImagenUrl : ""
                    }).ToList()
            };

            return View(model);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}