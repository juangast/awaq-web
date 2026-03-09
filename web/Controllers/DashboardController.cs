using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using web.Models;

namespace web.Controllers;

public class DashboardController : Controller
{
    public IActionResult Progress()
    {
        return View();
    }
}
