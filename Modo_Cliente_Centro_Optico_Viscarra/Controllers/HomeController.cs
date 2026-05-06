using Modo_Cliente_Centro_Optico_Viscarra.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Modo_Cliente_Centro_Optico_Viscarra.Controllers
{
    public class HomeController : Controller
    {
        // Reemplaza 'TuContextoDB' por el nombre real de tu DbContext (ej. BellezaEntities)
        private CentroOpticoEntities db = new CentroOpticoEntities();

        public ActionResult Index()
        {
            // 1. Cargamos las categorías para el carrusel
            ViewBag.Categorias = db.Categorias.Where(c => c.Activo == true).ToList();

            // 2. Tomamos 3 productos aleatorios destacados
            var productosDestacados = db.Productos
                                        .Where(p => p.Activo == true)
                                        .OrderBy(r => Guid.NewGuid())
                                        .Take(3)
                                        .ToList();

            return View(productosDestacados);
        }

        public ActionResult About()
        {
            return View();
        }

        public ActionResult Contact()
        {
            return View();
        }
    }
}