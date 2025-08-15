using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;


namespace CakesApp.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}

  

