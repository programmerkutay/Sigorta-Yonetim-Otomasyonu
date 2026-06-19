using Microsoft.AspNetCore.Mvc;

namespace YapayZekaEntegrasyonu.ViewComponents.AdminLayoutViewComponents
{
    public class _AdminLayoutSwitcherComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {  
            return View();
        }
    }
}
