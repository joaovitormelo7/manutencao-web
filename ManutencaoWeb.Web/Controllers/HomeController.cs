using Microsoft.AspNetCore.Mvc;
namespace ManutencaoWeb.Web.Controllers;
public class HomeController : Controller
{
    public IActionResult Index() => View();
}
