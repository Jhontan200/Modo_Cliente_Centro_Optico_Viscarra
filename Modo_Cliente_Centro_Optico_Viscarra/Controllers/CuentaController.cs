using Modo_Cliente_Centro_Optico_Viscarra.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace Modo_Cliente_Centro_Optico_Viscarra.Controllers
{
    public class CuentaController : Controller
    {
        private CentroOpticoEntities db = new CentroOpticoEntities();

        // ==========================================
        // REGISTRO
        // ==========================================
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterVM model)
        {
            if (!ModelState.IsValid) return View(model);

            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    // 1. Crear el objeto Usuario
                    var nuevoUsuario = new Usuarios
                    {
                        Correo = model.Correo,
                        PasswordHash = model.Password, // Texto plano según tu petición
                        Rol = "Cliente",
                        Activo = true,
                        FechaRegistro = DateTime.Now
                    };

                    db.Usuarios.Add(nuevoUsuario);
                    db.SaveChanges();

                    // 2. Crear Datos Personales
                    var datos = new Datos_Personales
                    {
                        UsuarioID = nuevoUsuario.UsuarioID,
                        Nombres = model.Nombres,
                        ApellidoPaterno = model.ApellidoPaterno,
                        ApellidoMaterno = model.ApellidoMaterno,
                        CI = model.CI,
                        Telefono = model.Telefono,
                        Activo = true
                    };

                    db.Datos_Personales.Add(datos);
                    db.SaveChanges();

                    transaction.Commit();

                    // ==========================================
                    // LÓGICA DE AUTO-LOGIN (NUEVO)
                    // ==========================================
                    // Preparamos el nombre completo para la sesión
                    string nombreCompleto = $"{datos.Nombres} {datos.ApellidoPaterno} {datos.ApellidoMaterno}".Trim();

                    // Guardamos en sesión igual que en el método Login
                    Session["UsuarioID"] = nuevoUsuario.UsuarioID;
                    Session["Rol"] = nuevoUsuario.Rol;
                    Session["Nombre"] = nombreCompleto;
                    Session["NombreUsuario"] = nombreCompleto;

                    // Redirigimos directamente al Home o al Carrito
                    return RedirectToAction("Index", "Home");
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    ModelState.AddModelError("", "Error al registrar: El correo podría ya estar en uso o hubo un problema técnico.");
                    return View(model);
                }
            }
        }
        // ==========================================
        // LOGIN
        // ==========================================
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginVM model, string returnUrl)
        {
            if (!ModelState.IsValid) return View(model);

            // 1. Validar dominio gmail
            if (!model.Correo.Trim().EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase))
            {
                TempData["LoginError"] = "Solo se permiten correos con dominio @gmail.com";
                ViewBag.ReturnUrl = returnUrl;
                return View(model);
            }

            // 2. Búsqueda con texto plano (según tu lógica actual)
            var usuario = db.Usuarios.FirstOrDefault(u => u.Correo == model.Correo
                                             && u.PasswordHash == model.Password
                                             && u.Rol == "Cliente"
                                             && u.Activo == true);

            if (usuario != null)
            {
                var datos = db.Datos_Personales.FirstOrDefault(d => d.UsuarioID == usuario.UsuarioID);

                Session["UsuarioID"] = usuario.UsuarioID;
                Session["Rol"] = usuario.Rol;

                string nombreCompleto = "Cliente";
                if (datos != null)
                {
                    nombreCompleto = $"{datos.Nombres} {datos.ApellidoPaterno} {datos.ApellidoMaterno}".Trim();
                }

                Session["Nombre"] = nombreCompleto;
                Session["NombreUsuario"] = nombreCompleto;

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                return RedirectToAction("Index", "Home");
            }

            TempData["LoginError"] = "Credenciales incorrectas o cuenta inactiva.";
            ViewBag.ReturnUrl = returnUrl;
            return View(model);
        }

        // ==========================================
        // LOGOUT
        // ==========================================
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "Home");
        }

        // ==========================================
        // UTILIDADES
        // ==========================================
        private string Hash(string texto)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(texto));
                return Convert.ToBase64String(bytes);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}