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
    public class Datos_PersonalesController : Controller
    {
        private CentroOpticoEntities db = new CentroOpticoEntities();

        // GET: Datos_Personales
        public async Task<ActionResult> Index()
        {
            var datos_Personales = db.Datos_Personales.Include(d => d.Usuarios);
            return View(await datos_Personales.ToListAsync());
        }

        // GET: Datos_Personales/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Datos_Personales datos_Personales = await db.Datos_Personales.FindAsync(id);
            if (datos_Personales == null)
            {
                return HttpNotFound();
            }
            return View(datos_Personales);
        }

        // GET: Datos_Personales/Create
        public ActionResult Create()
        {
            ViewBag.UsuarioID = new SelectList(db.Usuarios, "UsuarioID", "Correo");
            return View();
        }

        // POST: Datos_Personales/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "DatosID,UsuarioID,Nombres,ApellidoPaterno,ApellidoMaterno,CI,Telefono,Activo")] Datos_Personales datos_Personales)
        {
            if (ModelState.IsValid)
            {
                db.Datos_Personales.Add(datos_Personales);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.UsuarioID = new SelectList(db.Usuarios, "UsuarioID", "Correo", datos_Personales.UsuarioID);
            return View(datos_Personales);
        }

        // GET: Datos_Personales/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Datos_Personales datos_Personales = await db.Datos_Personales.FindAsync(id);
            if (datos_Personales == null)
            {
                return HttpNotFound();
            }
            ViewBag.UsuarioID = new SelectList(db.Usuarios, "UsuarioID", "Correo", datos_Personales.UsuarioID);
            return View(datos_Personales);
        }

        // POST: Datos_Personales/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "DatosID,UsuarioID,Nombres,ApellidoPaterno,ApellidoMaterno,CI,Telefono,Activo")] Datos_Personales datos_Personales)
        {
            if (ModelState.IsValid)
            {
                db.Entry(datos_Personales).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.UsuarioID = new SelectList(db.Usuarios, "UsuarioID", "Correo", datos_Personales.UsuarioID);
            return View(datos_Personales);
        }

        // GET: Datos_Personales/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Datos_Personales datos_Personales = await db.Datos_Personales.FindAsync(id);
            if (datos_Personales == null)
            {
                return HttpNotFound();
            }
            return View(datos_Personales);
        }

        // POST: Datos_Personales/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            Datos_Personales datos_Personales = await db.Datos_Personales.FindAsync(id);
            db.Datos_Personales.Remove(datos_Personales);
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