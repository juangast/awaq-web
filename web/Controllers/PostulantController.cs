using Microsoft.AspNetCore.Mvc;
using web.Models;

namespace web.Controllers
{
    public class PostulantController : Controller
    {
        [HttpGet]
        public IActionResult Postulant()
        {
            var model = new PostulantViewModel
            {
                NombreCompleto = "Juan Pérez García",
                CorreoElectronico = "juan.perez@ejemplo.com",
                Pais = "Mexico",
                Ciudad = "",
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
                TempData["Confirmacion"] = "¡Te has postulado exitosamente! Pronto recibirás noticias.";
                return RedirectToAction("Postulant");
            }
            return View(model);
        }
    }
}
