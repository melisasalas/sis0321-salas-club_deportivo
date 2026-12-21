using System.Diagnostics;
using ClubDeportivo.Web.Constants;
using ClubDeportivo.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClubDeportivo.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    // Cualquier usuario autenticado puede entrar.
    public IActionResult Index()
    {
        return View();
    }

    // Solo el administrador puede consultar esta página.
    [Authorize(Roles = Roles.Administrador)]
    public IActionResult Privacy()
    {
        return View();
    }

    // La página de error debe poder mostrarse incluso sin sesión.
    [AllowAnonymous]
    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}