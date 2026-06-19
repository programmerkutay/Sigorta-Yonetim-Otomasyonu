using Microsoft.AspNetCore.Mvc;

namespace YapayZekaEntegrasyonu.ViewComponents.BlogViewComponents
{
    public class _BlogListBreadCrumbComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
