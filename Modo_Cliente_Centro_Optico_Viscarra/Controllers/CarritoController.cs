using Modo_Cliente_Centro_Optico_Viscarra.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Modo_Cliente_Centro_Optico_Viscarra.Controllers
{
    public class CarritoController : Controller
    {
        private CentroOpticoEntities db = new CentroOpticoEntities();

        private List<CarritoItemVM> ObtenerCarrito()
        {
            if (Session["Carrito"] == null)
            {
                Session["Carrito"] = new List<CarritoItemVM>();
            }
            return (List<CarritoItemVM>)Session["Carrito"];
        }

        public ActionResult Index()
        {
            var carrito = ObtenerCarrito();
            Session["CarritoCantidad"] = ObtenerCantidadCarrito();
            return View(carrito);
        }

        // ==========================================
        // ACTUALIZADO: Redirección al Checkout
        // ==========================================
        public ActionResult FinalizarCompra()
        {
            if (Session["UsuarioID"] == null)
            {
                // Enviamos al login y guardamos la intención de volver al Checkout de "Pedidos"
                return RedirectToAction("Login", "Cuenta", new { returnUrl = Url.Action("Checkout", "Pedidos") });
            }

            // Si ya está logueado, va directo al Checkout de Pedidos
            return RedirectToAction("Checkout", "Pedidos");
        }

        public ActionResult Agregar(int id, int cantidad = 1)
        {
            var producto = db.Productos.Find(id);
            if (producto == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var carrito = ObtenerCarrito();
            var item = carrito.FirstOrDefault(x => x.ProductoID == id);

            if (item == null)
            {
                if (producto.Stock >= cantidad)
                {
                    carrito.Add(new CarritoItemVM
                    {
                        ProductoID = producto.ProductoID,
                        Nombre = producto.Nombre,
                        Precio = producto.Precio,
                        ImagenUrl = producto.ImagenUrl,
                        Cantidad = cantidad
                    });
                }
                else
                {
                    TempData["StockAlerta"] = "No puedes agregar esa cantidad. Stock disponible: " + producto.Stock;
                }
            }
            else
            {
                if (item.Cantidad + cantidad <= producto.Stock)
                {
                    item.Cantidad += cantidad;
                }
                else
                {
                    item.Cantidad = (int)producto.Stock;
                    TempData["StockAlerta"] = "Se alcanzó el límite de stock disponible para " + producto.Nombre;
                }
            }

            Session["CarritoCantidad"] = ObtenerCantidadCarrito();

            if (Request.UrlReferrer != null)
            {
                return Redirect(Request.UrlReferrer.ToString());
            }

            return RedirectToAction("Index");
        }

        public ActionResult Aumentar(int id)
        {
            var item = ObtenerCarrito().FirstOrDefault(x => x.ProductoID == id);
            var productoBD = db.Productos.Find(id);

            if (item != null && productoBD != null)
            {
                if (item.Cantidad < productoBD.Stock)
                {
                    item.Cantidad++;
                }
                else
                {
                    TempData["StockAlerta"] = "Lo sentimos, no tenemos más unidades de " + productoBD.Nombre + " en stock.";
                }
            }

            Session["CarritoCantidad"] = ObtenerCantidadCarrito();
            return RedirectToAction("Index");
        }

        public ActionResult Disminuir(int id)
        {
            var carrito = ObtenerCarrito();
            var item = carrito.FirstOrDefault(x => x.ProductoID == id);

            if (item != null)
            {
                item.Cantidad--;
                if (item.Cantidad <= 0)
                {
                    carrito.Remove(item);
                }
            }

            Session["CarritoCantidad"] = ObtenerCantidadCarrito();
            return RedirectToAction("Index");
        }

        public ActionResult Eliminar(int id)
        {
            var carrito = ObtenerCarrito();
            var item = carrito.FirstOrDefault(x => x.ProductoID == id);

            if (item != null)
            {
                carrito.Remove(item);
            }

            Session["CarritoCantidad"] = ObtenerCantidadCarrito();
            return RedirectToAction("Index");
        }

        public int ObtenerCantidadCarrito()
        {
            return ObtenerCarrito().Sum(x => x.Cantidad);
        }
    }
}