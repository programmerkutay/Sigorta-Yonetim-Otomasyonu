using Microsoft.AspNetCore.Mvc;

namespace YapayZekaEntegrasyonu.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.ControllerName = "Dashboard";
            ViewBag.PageName = "Hızlı Bakış Tabloları";
            return View();
        }
    }
}
