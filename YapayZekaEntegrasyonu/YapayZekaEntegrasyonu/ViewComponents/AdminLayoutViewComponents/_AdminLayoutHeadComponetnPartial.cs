using Microsoft.AspNetCore.Mvc;

namespace YapayZekaEntegrasyonu.ViewComponents.AdminLayoutViewComponents
{
    public class _AdminLayoutHeadComponetnPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
