using Microsoft.AspNetCore.Mvc;
using web.Models;

namespace web.Controllers
{
    public class PostulantController : Controller
    {
        
        [HttpGet]
        public IActionResult Postulant()
        {
            // Simulamos la carga de datos del usuario, pero dejamos la ciudad vacía
            // tal y como fue solicitado por tu profesora.
            var model = new PostulantViewModel
            {
                NombreCompleto = "Juan Pérez García",
                CorreoElectronico = "juan.perez@ejemplo.com",
                Pais = "Mexico",
                Ciudad = "", // Queda vacío
                FechaNacimiento = new System.DateTime(2005, 5, 24),
                Telefono = "+52 81 1234 5678"
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult Postulant(PostulantViewModel model)
        {
            if (ModelState.IsValid)
            {
                return RedirectToAction("Postulant");
            }
            return View(model);
        }
    }
}
