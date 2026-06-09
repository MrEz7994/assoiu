using Microsoft.AspNetCore.Mvc;

namespace homework3.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
