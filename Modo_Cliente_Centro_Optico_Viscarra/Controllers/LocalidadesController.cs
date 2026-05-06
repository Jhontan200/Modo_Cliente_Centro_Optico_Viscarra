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
    public class LocalidadesController : Controller
    {
        private CentroOpticoEntities db = new CentroOpticoEntities();

        // GET: Localidades
        public async Task<ActionResult> Index()
        {
            var localidades = db.Localidades.Include(l => l.Municipios);
            return View(await localidades.ToListAsync());
        }

        // GET: Localidades/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Localidades localidades = await db.Localidades.FindAsync(id);
            if (localidades == null)
            {
                return HttpNotFound();
            }
            return View(localidades);
        }

        // GET: Localidades/Create
        public ActionResult Create()
        {
            ViewBag.MunicipioID = new SelectList(db.Municipios, "MunicipioID", "Nombre");
            return View();
        }

        // POST: Localidades/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "LocalidadID,MunicipioID,Nombre,Activo")] Localidades localidades)
        {
            if (ModelState.IsValid)
            {
                db.Localidades.Add(localidades);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.MunicipioID = new SelectList(db.Municipios, "MunicipioID", "Nombre", localidades.MunicipioID);
            return View(localidades);
        }

        // GET: Localidades/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Localidades localidades = await db.Localidades.FindAsync(id);
            if (localidades == null)
            {
                return HttpNotFound();
            }
            ViewBag.MunicipioID = new SelectList(db.Municipios, "MunicipioID", "Nombre", localidades.MunicipioID);
            return View(localidades);
        }

        // POST: Localidades/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "LocalidadID,MunicipioID,Nombre,Activo")] Localidades localidades)
        {
            if (ModelState.IsValid)
            {
                db.Entry(localidades).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.MunicipioID = new SelectList(db.Municipios, "MunicipioID", "Nombre", localidades.MunicipioID);
            return View(localidades);
        }

        // GET: Localidades/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Localidades localidades = await db.Localidades.FindAsync(id);
            if (localidades == null)
            {
                return HttpNotFound();
            }
            return View(localidades);
        }

        // POST: Localidades/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            Localidades localidades = await db.Localidades.FindAsync(id);
            db.Localidades.Remove(localidades);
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