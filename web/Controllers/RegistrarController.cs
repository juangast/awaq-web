using Microsoft.AspNetCore.Mvc;
using web.Models;

namespace web.Controllers;

public class RegistrarController : Controller
{
    public IActionResult Registrar()
    {
        return View(new UsuarioRegistro());
    }
}
