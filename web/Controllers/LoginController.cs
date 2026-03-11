using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using web.Models;

namespace web.Controllers;

public class LoginController : Controller
{
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(UsuarioLogin usr)
    {
        if (ModelState.IsValid)
        {
            if (usr.Username == "Juan" && usr.Password == "123")
            {

                int idUsuario = 0;
                if(usr.Username == "Juan")
                {
                    idUsuario = 1;
                }
                else
                {
                    idUsuario = 2;
                }

                HttpContext.Session.SetString("username",usr.Username);
                HttpContext.Session.SetInt32("idUsuario",idUsuario);

                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewData["MensajeError"] = "Usuario o contraseña incorreta";
            }
        }

        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
