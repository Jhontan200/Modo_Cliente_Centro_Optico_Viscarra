using Modo_Cliente_Centro_Optico_Viscarra.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Modo_Cliente_Centro_Optico_Viscarra.Controllers
{
    public class PerfilController : Controller
    {
        private CentroOpticoEntities db = new CentroOpticoEntities();

        // GET: /Perfil/Index
        public ActionResult Index()
        {
            if (Session["UsuarioID"] == null) return RedirectToAction("Login", "Cuenta");

            int usuarioID = Convert.ToInt32(Session["UsuarioID"]);

            var datos = db.Datos_Personales.FirstOrDefault(d => d.UsuarioID == usuarioID && d.Activo == true);
            var usuario = db.Usuarios.FirstOrDefault(u => u.UsuarioID == usuarioID && u.Activo == true);

            if (datos == null || usuario == null)
            {
                TempData["Error"] = "Tu cuenta no está activa o no se encontraron datos.";
                return RedirectToAction("Login", "Cuenta");
            }

            var model = new PerfilViewModel
            {
                UsuarioID = usuarioID,
                Nombres = datos.Nombres,
                ApellidoPaterno = datos.ApellidoPaterno,
                ApellidoMaterno = datos.ApellidoMaterno,
                Correo = usuario.Correo,
                Telefono = datos.Telefono,
                CI = datos.CI
            };

            return View(model);
        }

        // GET: /Perfil/Editar
        public ActionResult Editar()
        {
            if (Session["UsuarioID"] == null) return RedirectToAction("Login", "Cuenta");

            int usuarioID = Convert.ToInt32(Session["UsuarioID"]);

            // Unimos los datos personales con el correo del usuario
            var datos = db.Datos_Personales.FirstOrDefault(d => d.UsuarioID == usuarioID);
            var usuario = db.Usuarios.Find(usuarioID);

            if (datos == null || usuario == null) return HttpNotFound();

            var model = new PerfilViewModel
            {
                UsuarioID = usuarioID,
                Nombres = datos.Nombres,
                ApellidoPaterno = datos.ApellidoPaterno,
                ApellidoMaterno = datos.ApellidoMaterno,
                Correo = usuario.Correo, // Importante para la vista readonly
                Telefono = datos.Telefono,
                CI = datos.CI
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(PerfilViewModel model)
        {
            if (Session["UsuarioID"] == null) return RedirectToAction("Login", "Cuenta");

            // Eliminamos la validación de Correo si es solo lectura para evitar conflictos
            ModelState.Remove("Correo");

            if (!ModelState.IsValid) return View(model);

            int usuarioID = Convert.ToInt32(Session["UsuarioID"]);

            try
            {
                var datos = db.Datos_Personales.FirstOrDefault(d => d.UsuarioID == usuarioID);
                var usuario = db.Usuarios.Find(usuarioID);

                if (datos != null && usuario != null)
                {
                    // No actualizamos el correo si es solo lectura en la vista, 
                    // pero mantenemos el estado activo.
                    usuario.Activo = true;
                    db.Entry(usuario).State = EntityState.Modified;

                    // Actualizamos datos personales
                    datos.Nombres = model.Nombres;
                    datos.ApellidoPaterno = model.ApellidoPaterno;
                    datos.ApellidoMaterno = model.ApellidoMaterno;
                    datos.Telefono = model.Telefono;
                    datos.CI = model.CI;
                    datos.Activo = true;

                    db.Entry(datos).State = EntityState.Modified;
                    db.SaveChanges();

                    // Sincronizar sesión para el Layout
                    // CORRECCIÓN:
                    string nombreCompleto = $"{datos.Nombres} {datos.ApellidoPaterno} {datos.ApellidoMaterno}".Trim();
                    Session["Nombre"] = nombreCompleto;
                    Session["NombreUsuario"] = nombreCompleto; // También actualiza esta por si el layout usa esta variable

                    TempData["MensajeExito"] = "Perfil actualizado con éxito.";
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "No se pudo guardar: " + ex.Message);
                return View(model);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}