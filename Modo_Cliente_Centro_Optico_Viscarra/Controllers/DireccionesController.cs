using Modo_Cliente_Centro_Optico_Viscarra.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Modo_Cliente_Centro_Optico_Viscarra.Controllers
{
    public class DireccionesController : Controller
    {
        private CentroOpticoEntities db = new CentroOpticoEntities();

        // --- LISTADO ---
        public ActionResult Index()
        {
            if (Session["UsuarioID"] == null) return RedirectToAction("Login", "Cuenta");
            int usuarioID = Convert.ToInt32(Session["UsuarioID"]);

            var direcciones = db.Direcciones
                                .Include(d => d.Zonas.Localidades.Municipios.Departamentos)
                                .Where(d => d.UsuarioID == usuarioID && d.Activo == true)
                                .ToList();

            return View(direcciones);
        }

        // --- DETALLES ---
        public ActionResult Details(int? id)
        {
            if (Session["UsuarioID"] == null) return RedirectToAction("Login", "Cuenta");
            if (id == null) return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);

            int usuarioID = Convert.ToInt32(Session["UsuarioID"]);
            var direccion = db.Direcciones
                .Include(d => d.Zonas.Localidades.Municipios.Departamentos)
                .FirstOrDefault(d => d.DireccionID == id && d.UsuarioID == usuarioID);

            if (direccion == null) return HttpNotFound();
            return View(direccion);
        }

        // --- CREACIÓN (GET) ---
        public ActionResult Create()
        {
            if (Session["UsuarioID"] == null) return RedirectToAction("Login", "Cuenta");

            // Cargamos solo los departamentos para iniciar la cascada
            ViewBag.DepartamentoID = new SelectList(db.Departamentos.Where(d => d.Activo == true), "DepartamentoID", "Nombre");
            return View();
        }

        // --- CREACIÓN (POST) ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Direcciones direccion)
        {
            if (Session["UsuarioID"] == null) return RedirectToAction("Login", "Cuenta");

            direccion.UsuarioID = Convert.ToInt32(Session["UsuarioID"]);
            direccion.Activo = true;

            ValidarModelo(direccion);

            if (ModelState.IsValid)
            {
                db.Direcciones.Add(direccion);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.DepartamentoID = new SelectList(db.Departamentos.Where(d => d.Activo == true), "DepartamentoID", "Nombre");
            return View(direccion);
        }

        // --- EDICIÓN (GET) ---
        public ActionResult Edit(int? id)
        {
            if (Session["UsuarioID"] == null) return RedirectToAction("Login", "Cuenta");
            if (id == null) return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);

            int usuarioID = Convert.ToInt32(Session["UsuarioID"]);

            // Incluimos la jerarquía para saber qué Departamento/Municipio pre-seleccionar
            var direccion = db.Direcciones
                .Include(d => d.Zonas.Localidades.Municipios)
                .FirstOrDefault(d => d.DireccionID == id && d.UsuarioID == usuarioID);

            if (direccion == null) return HttpNotFound();

            // Lógica para pre-cargar los DropDowns en la edición
            var deptoID = direccion.Zonas.Localidades.Municipios.DepartamentoID;
            var muniID = direccion.Zonas.Localidades.MunicipioID;
            var locID = direccion.Zonas.LocalidadID;

            ViewBag.DepartamentoID = new SelectList(db.Departamentos.Where(d => d.Activo == true), "DepartamentoID", "Nombre", deptoID);
            ViewBag.MunicipioID = new SelectList(db.Municipios.Where(m => m.DepartamentoID == deptoID), "MunicipioID", "Nombre", muniID);
            ViewBag.LocalidadID = new SelectList(db.Localidades.Where(l => l.MunicipioID == muniID), "LocalidadID", "Nombre", locID);
            ViewBag.ZonaID = new SelectList(db.Zonas.Where(z => z.LocalidadID == locID), "ZonaID", "Nombre", direccion.ZonaID);

            return View(direccion);
        }

        // --- EDICIÓN (POST) ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Direcciones direccion)
        {
            if (Session["UsuarioID"] == null) return RedirectToAction("Login", "Cuenta");

            direccion.UsuarioID = Convert.ToInt32(Session["UsuarioID"]);
            direccion.Activo = true;

            ValidarModelo(direccion);

            if (ModelState.IsValid)
            {
                db.Entry(direccion).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            // En caso de error, recargamos el primer nivel
            ViewBag.DepartamentoID = new SelectList(db.Departamentos.Where(d => d.Activo == true), "DepartamentoID", "Nombre");
            return View(direccion);
        }

        // --- MÉTODOS PARA CASCADA AJAX (JSON) ---

        public JsonResult GetMunicipios(int id)
        {
            var data = db.Municipios.Where(m => m.DepartamentoID == id && m.Activo == true)
                         .Select(m => new { Value = m.MunicipioID, Text = m.Nombre }).ToList();
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetLocalidades(int id)
        {
            var data = db.Localidades.Where(l => l.MunicipioID == id && l.Activo == true)
                         .Select(l => new { Value = l.LocalidadID, Text = l.Nombre }).ToList();
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetZonas(int id)
        {
            var data = db.Zonas.Where(z => z.LocalidadID == id && z.Activo == true)
                         .Select(z => new { Value = z.ZonaID, Text = z.Nombre }).ToList();
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        private void ValidarModelo(Direcciones d)
        {
            if (string.IsNullOrWhiteSpace(d.Calle_Avenida))
                ModelState.AddModelError("Calle_Avenida", "La calle o avenida es obligatoria.");
            if (string.IsNullOrWhiteSpace(d.Numero_Puerta))
                ModelState.AddModelError("Numero_Puerta", "El número de casa/puerta es obligatorio.");
            if (string.IsNullOrWhiteSpace(d.Referencia))
                ModelState.AddModelError("Referencia", "La referencia es obligatoria.");
            if (d.ZonaID <= 0)
                ModelState.AddModelError("ZonaID", "Debe seleccionar una ubicación completa (Zona).");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}