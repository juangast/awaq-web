using System.ComponentModel;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Reflection.Metadata;
using System.Xml;
using Microsoft.AspNetCore.Mvc;
using web.Services;
using web.Models;
using System.Runtime.CompilerServices;
using System.Net;

namespace web.Controllers;

public class DashboardController : Controller {

    // Services are injected by the program during the bootstrapping.
    // We expect to decouple from whichever the real data source is (next sprint will add API).
    private IUserProgressService _userProgress;

    public DashboardController(IUserProgressService userProgress){
        _userProgress = userProgress;
    }

    public async Task<IActionResult> Progress(){

        var userId = HttpContext.Session.GetInt32("idUsuario");

        if(userId == null) return RedirectToAction("Login","Login");
        
        var username = HttpContext.Session.GetString("username");
        var picturePath = HttpContext.Session.GetString("picturePath");

        UserProgressViewModel progress = await _userProgress.GetBySession(userId.Value, username!, picturePath!);

        return View(progress);
    }
}
