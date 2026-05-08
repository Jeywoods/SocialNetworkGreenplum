using Microsoft.AspNetCore.Mvc;

namespace GreenswampSite.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
    public IActionResult About() => View();
    public IActionResult Contact() => View();
    public IActionResult Privacy() => View();
    public IActionResult Tos() => View();
    public IActionResult NotFound() => View();
}