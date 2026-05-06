using Modo_Cliente_Centro_Optico_Viscarra.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Modo_Cliente_Centro_Optico_Viscarra.Controllers
{
    public class CheckoutController : Controller
    {
        private CentroOpticoEntities db = new CentroOpticoEntities();

        // 1. Muestra el formulario de pago
        // GET: /Checkout/Index
        public ActionResult Index()
        {
            if (Session["UsuarioID"] == null)
            {
                return RedirectToAction("Login", "Cuenta", new { returnUrl = Url.Action("Index", "Checkout") });
            }

            int usuarioID = Convert.ToInt32(Session["UsuarioID"]);
            var carrito = Session["Carrito"] as List<CarritoItemVM>;

            if (carrito == null || !carrito.Any())
            {
                return RedirectToAction("Index", "Carrito");
            }

            var model = new CheckoutViewModel
            {
                TotalCalculado = carrito.Sum(x => x.Precio * x.Cantidad),
                MetodosPago = db.Metodos_Pago.Where(m => m.Activo == true).ToList(),
                DireccionesUsuario = db.Direcciones.Where(d => d.UsuarioID == usuarioID && d.Activo == true).ToList()
            };

            // Apuntamos a la ruta física donde tienes tu vista actualmente
            return View("Checkout", model);
        }

        // 2. Procesa la compra en la Base de Datos
        // POST: /Checkout/ProcesarPago
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ProcesarPago(int metodoPagoID, int direccionID)
        {
            if (Session["UsuarioID"] == null) return RedirectToAction("Login", "Cuenta");

            int usuarioID = Convert.ToInt32(Session["UsuarioID"]);
            var carrito = Session["Carrito"] as List<CarritoItemVM>;

            if (carrito == null || !carrito.Any()) return RedirectToAction("Index", "Carrito");

            // 1. Validar que el método de pago exista y ver si es PayPal
            var metodo = db.Metodos_Pago.Find(metodoPagoID);
            if (metodo == null)
            {
                TempData["Error"] = "El método de pago seleccionado no es válido.";
                return RedirectToAction("Index");
            }
            bool esPayPal = metodo.Nombre.ToLower().Contains("paypal");

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    decimal totalCompra = Math.Round(carrito.Sum(x => x.Precio * x.Cantidad), 2);

                    // A. CREAR EL PEDIDO
                    var nuevoPedido = new Pedidos
                    {
                        UsuarioID = usuarioID,
                        DireccionID = direccionID,
                        Fecha = DateTime.Now,
                        Total = totalCompra,
                        EstadoPedido = "PROCESANDO",
                        Activo = true
                    };
                    db.Pedidos.Add(nuevoPedido);
                    db.SaveChanges(); // Guardamos para obtener el PedidoID

                    // B. CREAR DETALLES Y DESCONTAR STOCK
                    foreach (var item in carrito)
                    {
                        var detalle = new Detalle_Pedido
                        {
                            PedidoID = nuevoPedido.PedidoID,
                            ProductoID = item.ProductoID,
                            Cantidad = item.Cantidad,
                            PrecioUnitario = Math.Round(item.Precio, 2),
                            Activo = true
                        };
                        db.Detalle_Pedido.Add(detalle);

                        var producto = db.Productos.Find(item.ProductoID);
                        if (producto != null)
                        {
                            if (producto.Stock < item.Cantidad)
                            {
                                throw new Exception("Stock insuficiente para: " + producto.Nombre);
                            }
                            producto.Stock -= item.Cantidad;
                            db.Entry(producto).State = EntityState.Modified;
                        }
                    }

                    // C. REGISTRAR EL PAGO (Blindado contra errores de BD)
                    var pago = new Pagos
                    {
                        PedidoID = nuevoPedido.PedidoID,
                        MetodoPagoID = metodoPagoID,
                        MontoPagado = totalCompra,
                        FechaPago = DateTime.Now,
                        EstadoPago = "PENDIENTE",
                        PayPalOrderID = null, // Explícitamente null
                        TransaccionID = null, // Explícitamente null
                        Activo = true
                    };
                    db.Pagos.Add(pago);
                    db.SaveChanges();

                    dbContextTransaction.Commit();

                    // --- LÓGICA DE REDIRECCIÓN ---
                    if (esPayPal)
                    {
                        Session["PedidoTempID"] = nuevoPedido.PedidoID;
                        return RedirectToAction("Pagar", "PayPal", new
                        {
                            monto = totalCompra,
                            nombre = Session["Nombre"]?.ToString() ?? "Cliente",
                            producto = "Pedido #" + nuevoPedido.PedidoID
                        });
                    }

                    // Si no es PayPal (Efectivo)
                    Session["Carrito"] = null;
                    Session["CarritoCantidad"] = 0;
                    return RedirectToAction("Confirmacion", new { id = nuevoPedido.PedidoID });
                }
                catch (Exception ex)
                {
                    dbContextTransaction.Rollback();

                    // EXTRAER EL ERROR REAL DE SQL SERVER
                    var mensajeInner = ex.Message;
                    if (ex.InnerException != null)
                    {
                        mensajeInner = ex.InnerException.Message;
                        if (ex.InnerException.InnerException != null)
                        {
                            mensajeInner = ex.InnerException.InnerException.Message;
                        }
                    }

                    TempData["Error"] = "Error en la Base de Datos: " + mensajeInner;
                    return RedirectToAction("Index");
                }
            }
        }

        // 3. Muestra la pantalla de agradecimiento
        // GET: /Checkout/Confirmacion/5
        public ActionResult Confirmacion(int id)
        {
            // Incluimos las relaciones necesarias: Usuario y Detalles de Pedido
            var pedido = db.Pedidos
                           .Include(p => p.Usuarios) // Asegúrate que el nombre de la relación sea correcto en tu modelo
                           .Include(p => p.Detalle_Pedido.Select(d => d.Productos))
                           .FirstOrDefault(p => p.PedidoID == id);

            if (pedido == null) return RedirectToAction("Index", "Home");

            // Pasamos el modelo directamente a la vista
            return View(pedido);
        }
    }
}