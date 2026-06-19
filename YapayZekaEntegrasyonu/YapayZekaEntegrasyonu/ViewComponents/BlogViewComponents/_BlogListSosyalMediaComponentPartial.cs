using Microsoft.AspNetCore.Mvc;
using YapayZekaEntegrasyonu.Context;

namespace YapayZekaEntegrasyonu.ViewComponents.BlogViewComponents
{
    public class _BlogListSosyalMediaComponentPartial : ViewComponent
    {
        

        public IViewComponentResult Invoke()
        {
           
            return View();
        }
    }
}
