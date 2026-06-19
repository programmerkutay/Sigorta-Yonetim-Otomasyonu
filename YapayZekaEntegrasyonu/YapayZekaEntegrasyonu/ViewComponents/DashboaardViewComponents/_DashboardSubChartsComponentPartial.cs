using Microsoft.AspNetCore.Mvc;
using YapayZekaEntegrasyonu.Context;
using YapayZekaEntegrasyonu.Models;

namespace YapayZekaEntegrasyonu.ViewComponents.DashboaardViewComponents
{
    public class _DashboardSubChartsComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
