using Microsoft.AspNetCore.Mvc;

namespace YapayZekaEntegrasyonu.ViewComponents.DefaultViewComponents
{
    public class _DefaultNavbarComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
