using Microsoft.AspNetCore.Mvc;
using web.Models;

namespace web.Controllers
{
    public class PostulantController : Controller
    {
        [HttpGet]
        public IActionResult Postulant()
        {
            var model = new PostulantViewModel();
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
