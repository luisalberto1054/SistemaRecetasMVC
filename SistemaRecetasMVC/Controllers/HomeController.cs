using Microsoft.AspNetCore.Mvc;

namespace SistemaRecetasMVC.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
    public IActionResult Privacy() => View();
}
