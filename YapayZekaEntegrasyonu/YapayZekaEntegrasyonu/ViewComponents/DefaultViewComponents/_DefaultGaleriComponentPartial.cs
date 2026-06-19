using Microsoft.AspNetCore.Mvc;
using YapayZekaEntegrasyonu.Context;

namespace YapayZekaEntegrasyonu.ViewComponents.DefaultViewComponents
{
    public class _DefaultGaleriComponentPartial : ViewComponent
    {
        private readonly AIContext _context;
        public _DefaultGaleriComponentPartial(AIContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var values = _context.Galeris.ToList();
            return View(values);
        }
    }
}
