using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TajRegistration.Models;

namespace TajRegistration.Controllers;

[AllowAnonymous]
public class HomeController : Controller
{
    /// <summary>Landing page. Logged-in users go straight to their registrations.</summary>
    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Registrations");
        return View();
    }

    /// <summary>Friendly page for unexpected errors (e.g. the database is down).</summary>
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        Response.StatusCode = 500;
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }

    /// <summary>Friendly page for 404 (not found) and other status codes.</summary>
    [Route("Home/StatusCode/{code:int}")]
    public new IActionResult StatusCode(int code)
    {
        var model = code == 404
            ? new ErrorViewModel { Title = "Page not found", Message = "The page or registration you're looking for doesn't exist, or it isn't linked to your profile." }
            : new ErrorViewModel { Title = $"Something went wrong ({code})" };

        Response.StatusCode = code;
        return View("Error", model);
    }
}
