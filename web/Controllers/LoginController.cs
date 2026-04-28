using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using web.Models;
using web.Services;

namespace web.Controllers;

public class LoginController : Controller
{
    private readonly ILoginServices _loginServices;

    public LoginController(ILoginServices loginServices)
    {
        _loginServices = loginServices;
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(UsuarioLogin usr)
    {
        if (ModelState.IsValid)
        {
            var Usuario = await _loginServices.GetUserId(usr.Username,usr.Password);

            if (Usuario.IdUsuario == -1)
            {
                ViewData["MensajeError"] = "Usuario o contraseña incorrectos";
            }
            else
            {
                HttpContext.Session.SetString("username",usr.Username);
                HttpContext.Session.SetString("picturePath","student2.webp");
                HttpContext.Session.SetInt32("idUsuario",Usuario.IdUsuario);
                HttpContext.Session.SetString("tipoUsuario",Usuario.TipoUsuario);

                if (Usuario.TipoUsuario == "admin")
                    return RedirectToAction("Dashboard_Admin", "Home");
                else
                    return RedirectToAction("Dashboard_Usuarios","Home");
            }
        }

        return View();
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
