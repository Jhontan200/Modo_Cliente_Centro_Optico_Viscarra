using Modo_Cliente_Centro_Optico_Viscarra.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Modo_Cliente_Centro_Optico_Viscarra.Controllers
{
    public class PagosController : Controller
    {
        private CentroOpticoEntities db = new CentroOpticoEntities();

        // GET: Pagos
        public async Task<ActionResult> Index()
        {
            var pagos = db.Pagos.Include(p => p.Metodos_Pago).Include(p => p.Pedidos);
            return View(await pagos.ToListAsync());
        }

        // GET: Pagos/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Pagos pagos = await db.Pagos.FindAsync(id);
            if (pagos == null)
            {
                return HttpNotFound();
            }
            return View(pagos);
        }

        // GET: Pagos/Create
        public ActionResult Create()
        {
            ViewBag.MetodoPagoID = new SelectList(db.Metodos_Pago, "MetodoPagoID", "Nombre");
            ViewBag.PedidoID = new SelectList(db.Pedidos, "PedidoID", "EstadoPedido");
            return View();
        }

        // POST: Pagos/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "PagoID,PedidoID,MetodoPagoID,PayPalOrderID,TransaccionID,EstadoPago,MontoPagado,FechaPago,Activo")] Pagos pagos)
        {
            if (ModelState.IsValid)
            {
                db.Pagos.Add(pagos);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.MetodoPagoID = new SelectList(db.Metodos_Pago, "MetodoPagoID", "Nombre", pagos.MetodoPagoID);
            ViewBag.PedidoID = new SelectList(db.Pedidos, "PedidoID", "EstadoPedido", pagos.PedidoID);
            return View(pagos);
        }

        // GET: Pagos/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Pagos pagos = await db.Pagos.FindAsync(id);
            if (pagos == null)
            {
                return HttpNotFound();
            }
            ViewBag.MetodoPagoID = new SelectList(db.Metodos_Pago, "MetodoPagoID", "Nombre", pagos.MetodoPagoID);
            ViewBag.PedidoID = new SelectList(db.Pedidos, "PedidoID", "EstadoPedido", pagos.PedidoID);
            return View(pagos);
        }

        // POST: Pagos/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "PagoID,PedidoID,MetodoPagoID,PayPalOrderID,TransaccionID,EstadoPago,MontoPagado,FechaPago,Activo")] Pagos pagos)
        {
            if (ModelState.IsValid)
            {
                db.Entry(pagos).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.MetodoPagoID = new SelectList(db.Metodos_Pago, "MetodoPagoID", "Nombre", pagos.MetodoPagoID);
            ViewBag.PedidoID = new SelectList(db.Pedidos, "PedidoID", "EstadoPedido", pagos.PedidoID);
            return View(pagos);
        }

        // GET: Pagos/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Pagos pagos = await db.Pagos.FindAsync(id);
            if (pagos == null)
            {
                return HttpNotFound();
            }
            return View(pagos);
        }

        // POST: Pagos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            Pagos pagos = await db.Pagos.FindAsync(id);
            db.Pagos.Remove(pagos);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}