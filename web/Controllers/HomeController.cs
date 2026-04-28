using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using web.Models;

namespace web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        ViewData["username"] = HttpContext.Session.GetString("username");
        ViewData["idUsuario"] = HttpContext.Session.GetInt32("idUsuario");

        return View();
    }

    public IActionResult Preguntas()
    {
        return View();
    }

    public IActionResult Juego()
    {
        return View();
    }

    public IActionResult Dashboard_Admin()
    {
        return View();
    }

    public IActionResult Dashboard_Usuarios()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
