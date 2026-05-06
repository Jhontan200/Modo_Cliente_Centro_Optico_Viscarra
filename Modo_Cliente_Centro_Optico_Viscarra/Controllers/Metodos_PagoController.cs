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
    public class Metodos_PagoController : Controller
    {
        private CentroOpticoEntities db = new CentroOpticoEntities();

        // GET: Metodos_Pago
        public async Task<ActionResult> Index()
        {
            return View(await db.Metodos_Pago.ToListAsync());
        }

        // GET: Metodos_Pago/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Metodos_Pago metodos_Pago = await db.Metodos_Pago.FindAsync(id);
            if (metodos_Pago == null)
            {
                return HttpNotFound();
            }
            return View(metodos_Pago);
        }

        // GET: Metodos_Pago/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Metodos_Pago/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "MetodoPagoID,Nombre,Activo")] Metodos_Pago metodos_Pago)
        {
            if (ModelState.IsValid)
            {
                db.Metodos_Pago.Add(metodos_Pago);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View(metodos_Pago);
        }

        // GET: Metodos_Pago/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Metodos_Pago metodos_Pago = await db.Metodos_Pago.FindAsync(id);
            if (metodos_Pago == null)
            {
                return HttpNotFound();
            }
            return View(metodos_Pago);
        }

        // POST: Metodos_Pago/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "MetodoPagoID,Nombre,Activo")] Metodos_Pago metodos_Pago)
        {
            if (ModelState.IsValid)
            {
                db.Entry(metodos_Pago).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(metodos_Pago);
        }

        // GET: Metodos_Pago/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Metodos_Pago metodos_Pago = await db.Metodos_Pago.FindAsync(id);
            if (metodos_Pago == null)
            {
                return HttpNotFound();
            }
            return View(metodos_Pago);
        }

        // POST: Metodos_Pago/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            Metodos_Pago metodos_Pago = await db.Metodos_Pago.FindAsync(id);
            db.Metodos_Pago.Remove(metodos_Pago);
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