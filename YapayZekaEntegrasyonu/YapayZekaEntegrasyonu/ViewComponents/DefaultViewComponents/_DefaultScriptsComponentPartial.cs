using Microsoft.AspNetCore.Mvc;

namespace YapayZekaEntegrasyonu.ViewComponents.DefaultViewComponents
{
    public class _DefaultScriptsComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
